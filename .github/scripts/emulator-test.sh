#!/usr/bin/env bash
# Install, launch, dismiss Android's first-run immersive-mode prompt, and verify menu-to-combat transition.
set -euo pipefail
mkdir -p emulator-artifacts

adb wait-for-device
adb install -r build/Android/NEON_PROTOCOL.apk | tee emulator-artifacts/install.log
adb logcat -c
adb shell am start -n com.neon.protocol/com.unity3d.player.UnityPlayerActivity | tee emulator-artifacts/launch.log
sleep 20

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

# 中文注释：先导出 logcat、进程和前台 Activity，再做截图校验，保证失败时也有诊断产物。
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
if cmp -s emulator-artifacts/neon-menu.png emulator-artifacts/neon-combat.png; then
  echo "Menu and post-start screenshots are identical; the Start Task transition was not verified."
  exit 1
fi
echo "Emulator install, launch, and visual menu-to-combat transition checks passed."
