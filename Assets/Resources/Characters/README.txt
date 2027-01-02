NEON PROTOCOL 二次元科幻真模型说明

已导入真模型（免费合法）：
- Broadside 2037「Free Anime VRChat Avatars: Cyberpunk Pack」
- 授权：CC0 1.0（public domain），可商用、可修改、无需署名
- 来源：https://broadside2037.itch.io/free-vrchat-avatars-cyberpunk
- 玩家：Ramz #112（蓝发、面罩、连帽衫，9,443 三角面，67 根 Humanoid 骨骼）
- 敌人：Komodo #4372（红发、面罩、连帽衫，9,453 三角面，67 根 Humanoid 骨骼）
- 1 单位 = 1 米，无自带动画片段，骨骼由 NeonRigAnimator 程序化驱动。

导入方式：
GitHub 文本快照通道不能提交二进制 FBX/贴图，模型以 base64 文本存放在
Assets/ModelData/*.b64.txt，编辑器加载/构建前由
Assets/Editor/NeonModelMaterializer.cs 解码还原为本目录下的
PlayerVisual.fbx / EnemyVisual.fbx 及 .fbm 贴图文件夹，Unity 正常导入，
GameBootstrap 通过 Resources/Characters/PlayerVisual 加载挂载。
构建日志出现「NEON MODEL MATERIALIZED / NEON MODEL OK」即真模型导入成功。

注意：概念设计图只是美术方向参考，不是 3D 模型，不能替代以上 FBX。
