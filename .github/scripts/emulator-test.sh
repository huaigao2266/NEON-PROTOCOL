#!/usr/bin/env bash
# Install, launch, dismiss Android's first-run immersive-mode prompt, and verify menu-to-combat transition.
set -euo pipefail
mkdir -p emulator-artifacts

adb wait-for-device
# 中文注释：记录模拟器实际 API 级别，镜像不匹配时日志可直接定位。
adb shell getprop ro.build.version.sdk | tee emulator-artifacts/sdk.txt || true
adb install -r build/Android/NEON_PROTOCOL.apk | tee emulator-artifacts/install.log
adb logcat -c
# 中文注释：上一轮进程在 JNI_OnLoad 后自发 SIG9 退出（模拟器冷启动竞态），
# 启动后轮询进程存活，死了就重拉，最多 3 次；仍失败才判测试失败。
LAUNCHED=0
for attempt in 1 2 3; do
  adb shell am force-stop com.neon.protocol || true
  adb shell am start -W -n com.neon.protocol/com.unity3d.player.UnityPlayerActivity | tee -a emulator-artifacts/launch.log
  for i in $(seq 1 15); do
    sleep 2
    if adb shell pidof com.neon.protocol > /dev/null 2>&1; then sleep 5; if adb shell pidof com.neon.protocol > /dev/null 2>&1; then LAUNCHED=1; break; fi; fi
  done
  if [ "$LAUNCHED" = "1" ]; then echo "Launch attempt $attempt alive." | tee -a emulator-artifacts/launch.log; break; fi
  echo "Launch attempt $attempt died, retrying." | tee -a emulator-artifacts/launch.log
  sleep 5
done
if [ "$LAUNCHED" != "1" ]; then
  adb logcat -d > emulator-artifacts/logcat.txt || true
  echo "Application died on every launch attempt."
  exit 1
fi
sleep 12

SIZE=$(adb shell wm size | grep -o '[0-9]*x[0-9]*' | tail -1)
W=${SIZE%x*}
H=${SIZE#*x}
if [ -z "$W" ] || [ -z "$H" ]; then
  echo "Unable to determine emulator screen size: $SIZE"
  exit 1
fi
if [ "$W" -lt "$H" ]; then T=$W; W=$H; H=$T; fi

# The Android immersive-mode confirmation is centered in the overlay's lower-right area.
# Tap its known relative location; if the dialog is absent this is a harmless background tap.
DISMISS_X=$((W * 63 / 100))
DISMISS_Y=$((H * 48 / 100))
adb shell input tap "$DISMISS_X" "$DISMISS_Y"
sleep 3

adb shell screencap -p /sdcard/neon-menu.png
adb pull /sdcard/neon-menu.png emulator-artifacts/neon-menu.png

# Tap the center of the Chinese "开始任务" button on the right side of the main menu.
TAP_X=$((W * 83 / 100))
TAP_Y=$((H * 38 / 100))
echo "Screen ${W}x${H}; dismiss tap ${DISMISS_X},${DISMISS_Y}; start tap ${TAP_X},${TAP_Y}" | tee emulator-artifacts/tap.log
adb shell input tap "$TAP_X" "$TAP_Y"
sleep 15

adb shell screencap -p /sdcard/neon-combat.png
adb pull /sdcard/neon-combat.png emulator-artifacts/neon-combat.png

# 中文注释：无论测试成功或失败，都先保存诊断材料。
adb logcat -d > emulator-artifacts/logcat.txt || true
adb shell pidof com.neon.protocol > emulator-artifacts/pid.txt || true
adb shell dumpsys activity activities > emulator-artifacts/foreground.txt || true

if grep -E "FATAL EXCEPTION|AndroidRuntime.*com.neon.protocol|Process com.neon.protocol.*died" emulator-artifacts/logcat.txt; then
  echo "Detected application crash."
  exit 1
fi
if [ ! -s emulator-artifacts/pid.txt ]; then
  echo "Application process is not running."
  exit 1
fi

# 必须同时证明触摸命中/按钮回调和 Combat 初始化；截图差异仅作为辅助证据。
if ! grep -E "NEON MENU: (Start button click received|Touch fallback hit Start button)" emulator-artifacts/logcat.txt; then
  echo "Start button did not receive a touch. See logcat.txt and tap.log."
  exit 1
fi
if ! grep -F "程序化战斗原型场景初始化完成" emulator-artifacts/logcat.txt; then
  echo "Combat scene initialization was not confirmed. See logcat.txt and foreground.txt."
  exit 1
fi
# Treat render/physics failures as test failures; a successful scene transition alone is insufficient.
if grep -E "NEON RENDER ERROR|Can't add component because class" emulator-artifacts/logcat.txt; then
  echo "Detected missing shader or physics component errors."
  exit 1
fi
# Both imported character prefabs must be loaded; fallback geometry is not an acceptable art pass.
if ! grep -F "NEON CHARACTER: loaded Characters/PlayerVisual" emulator-artifacts/logcat.txt; then
  echo "Player FBX prefab was not loaded."
  exit 1
fi
if ! grep -F "NEON CHARACTER: loaded Characters/EnemyVisual" emulator-artifacts/logcat.txt; then
  echo "Enemy FBX prefab was not loaded."
  exit 1
fi
if cmp -s emulator-artifacts/neon-menu.png emulator-artifacts/neon-combat.png; then
  echo "Warning: screenshots are identical despite transition logs; inspect captured images."
fi
echo "Emulator verified Start touch callback and Combat scene initialization."
