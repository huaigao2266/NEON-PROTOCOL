#!/usr/bin/env bash
# 中文注释：模拟器里安装 APK、启动、截图并检查崩溃日志
set -u
mkdir -p emulator-artifacts
adb wait-for-device
adb install -r build/Android/NEON_PROTOCOL.apk | tee emulator-artifacts/install.log
adb logcat -c
adb shell am start -n com.neon.protocol/com.unity3d.player.UnityPlayerActivity | tee emulator-artifacts/launch.log
sleep 20
adb shell screencap -p /sdcard/neon-menu.png
adb pull /sdcard/neon-menu.png emulator-artifacts/neon-menu.png
# 中文注释：点击屏幕右侧开始任务区域后截图战斗画面
adb shell input tap 1700 450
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
