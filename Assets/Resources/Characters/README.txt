NEON PROTOCOL 二次元科幻真模型放置说明

选定资源（免费合法）：
- Broadside 2037「Free Anime VRChat Avatars: Cyberpunk Pack」
- 授权：CC0 1.0（public domain），可商用、可修改、无需署名
- 来源：https://broadside2037.itch.io/free-vrchat-avatars-cyberpunk
- 规格：16 个二次元赛博朋克角色，67 根 Humanoid 骨骼，FBX/GLB/VRM，
  每角色约 9,101–12,389 三角面，1 单位 = 1 米，无自带动画片段。

放置方式（模型二进制文件不走文本快照提交，需下载后放入）：
1. 下载该包的 FBX 版 zip，解压。
2. 选一个角色 FBX 改名为 PlayerVisual.fbx 放到本目录，
   其 .fbm 贴图文件夹保持同名并放在本目录。
3. 再选一个角色（或同一角色）改名为 EnemyVisual.fbx 放到本目录。
4. Unity 导入后 GameBootstrap 会自动挂载到玩家/敌人根对象，
   NeonRigAnimator 按骨骼摆动，敌我用青蓝/红色调区分。
5. 构建日志出现「NEON MODEL OK」即确认真模型带骨骼导入成功；
   出现「NEON MODEL MISSING」说明模型未放入，仍是程序化外观兜底。

注意：概念设计图只是美术方向参考，不是 3D 模型，不能替代以上 FBX。
