#!/usr/bin/env bash
# 中文注释：模拟器里安装 APK、启动、截图并检查崩溃日志
set -u
mkdir -p emulator-artifacts
adb wait-for-device
adb install -r build/Android/NEON_PROTOCOL.apk | tee emulator-artifacts/install.log
adb logcat -c
adb shell am start -n com.neon.protocol/com.unity3d.player.UnityPlayerActivity | tee emulator-artifacts/launch.log
sleep 20
# 中文注释：先点掉安卓全屏提示框的 Got it，避免挡住开始任务按钮
adb shell uiautomator dump /sdcard/window_dump.xml >/dev/null 2>&1 || true
adb pull /sdcard/window_dump.xml emulator-artifacts/window_dump.xml >/dev/null 2>&1 || true
if [ -f emulator-artifacts/window_dump.xml ]; then
  BOUNDS=$(grep -o 'text="Got it"[^>]*bounds="\[[0-9]*,[0-9]*\]\[[0-9]*,[0-9]*\]"' emulator-artifacts/window_dump.xml | grep -o '\[[0-9]*,[0-9]*\]\[[0-9]*,[0-9]*\]' | head -1)
  if [ -n "$BOUNDS" ]; then
    X1=$(echo "$BOUNDS" | sed -E 's/\[([0-9]+),.*/\1/'); Y1=$(echo "$BOUNDS" | sed -E 's/\[[0-9]+,([0-9]+).*/\1/')
    X2=$(echo "$BOUNDS" | sed -E 's/.*\]\[([0-9]+),.*/\1/'); Y2=$(echo "$BOUNDS" | sed -E 's/.*,[0-9]+\]\[[0-9]+,([0-9]+)\]/\1/')
    adb shell input tap $(( (X1+X2)/2 )) $(( (Y1+Y2)/2 ))
    sleep 2
  fi
fi
adb shell screencap -p /sdcard/neon-menu.png
adb pull /sdcard/neon-menu.png emulator-artifacts/neon-menu.png
# 中文注释：开始任务按钮在截图(2560x1440)中位于右侧蓝色区域，中心约(2125,552)，即宽83%、高38%处；按实际分辨率换算点击，避免旧坐标(1700,450)落在按钮外
SIZE=$(adb shell wm size | grep -o '[0-9]*x[0-9]*' | tail -1)
W=${SIZE%x*}; H=${SIZE#*x}
# 中文注释：横屏时宽大于高；若取到竖屏尺寸则交换
if [ -n "$W" ] && [ -n "$H" ] && [ "$W" -lt "$H" ]; then T=$W; W=$H; H=$T; fi
TAP_X=$(( ${W:-2560} * 83 / 100 )); TAP_Y=$(( ${H:-1440} * 38 / 100 ))
echo "中文注释：屏幕 ${W}x${H}，点击开始任务坐标 ${TAP_X},${TAP_Y}" | tee emulator-artifacts/tap.log
adb shell input tap "$TAP_X" "$TAP_Y"
sleep 15
adb shell screencap -p /sdcard/neon-combat.png
adb pull /sdcard/neon-combat.png emulator-artifacts/neon-combat.png
adb logcat -d > emulator-artifacts/logcat.txt
if grep -E "FATAL EXCEPTION|AndroidRuntime.*com.neon.protocol|Process com.neon.protocol.*died" emulator-artifacts/logcat.txt; then
  echo "中文注释：检测到崩溃"
  exit 1
fi
adb shell pidof com.neon.protocol > emulator-artifacts/pid.txt || { echo "中文注释：进程未运行"; exit 1; }
echo "中文注释：模拟器测试通过"
