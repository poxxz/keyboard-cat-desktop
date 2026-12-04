# 星期三的键盘（Catnesday）

> **陪你敲完这一周 · Every day is Cat's Day.**
> 官网：[cat.poxxzz.xyz](https://cat.poxxzz.xyz)

一只住在桌面上的小猫：你打字它跟着敲键盘，你点鼠标它跟着点，接上手柄它抱着手柄玩；你听歌、看视频、开会、写代码、办公、赶图，它还会看懂你在干嘛，换上对应的小道具陪你。默认猫咪是金眼黑猫「星期三」。

本仓库 fork 自 [liangcyprus855-ship-it/keyboard-cat-desktop](https://github.com/liangcyprus855-ship-it/keyboard-cat-desktop)，现已独立发展和发布：新增的猫咪样式、手柄模式、皮肤工坊、场景互动、节假日提醒与国内下载/热更新通道都在这里，上游没有这些内容。当前版本 **v1.9.6**，完整更新记录见 [CHANGELOG.md](CHANGELOG.md)。

## 下载

- **官网**：[cat.poxxzz.xyz](https://cat.poxxzz.xyz)
- **GitHub**：[本仓库 Releases](https://github.com/poxxz/keyboard-cat-desktop/releases/latest)
- **Gitee（国内推荐，速度快）**：[镜像仓库 Releases](https://gitee.com/poxxz/keyboard-cat-desktop/releases)

支持 Windows 10 / 11。每个版本同时提供免安装绿色版 `KeyboardCat.exe` 和 NSIS 安装包。装好后应用会自动检查更新（Gitee 优先、GitHub 兜底），支持气泡原地进度条一键升级与轻量热更新。首次启动有三步互动引导，敲几下键盘、挑只猫、配一套键鼠就能上手。

## 功能

**猫咪样式（共 7 款）**

- 星期三（金眼黑猫，**默认**）、咖啡（简州狸花白猫）、英短银渐层、暹罗猫（本 fork 新增）
- 奶油橘猫、日本短尾三花、长毛虎斑（上游原有）

**皮肤工坊**

不用改代码就能捏自己的猫：4 大底模（英短 / 美短 / 布偶 / 折耳）、11 种脸纹、10 种胸腹样式、10 种身纹，还有前爪、尾型、瞳孔（包括无反光豆豆眼）、异瞳、10+ 配饰（铃铛、领结、眼镜、巫师帽、天使 / 恶魔翅膀、皇冠、光环等），配 HSV 色盘实时调色。皮肤存为 `.catskin` 文件，可导入导出分享；内置奶牛猫、警长猫等一键预设。自定义皮肤放在 `%AppData%\KeycatDesktop\Skins`，也可以在设置窗口里直接编辑。

**场景互动（纯本地识别，不联网、不上传）**

小猫会看你正在用什么软件，换上对应的反应：

- 听歌（网易云、QQ 音乐、酷狗、汽水音乐等）：靠 WASAPI 区分耳机和外放——戴耳机听歌，外放则摆出 2.5D 复古小音箱
- 看视频（B 站、爱奇艺、腾讯视频、抖音、直播等）：捧着爆米花一起看，并联动耳机 / 音箱状态
- 开会（腾讯会议、飞书、钉钉等）：戴耳麦、配 2.5D 线圈本，安静陪伴
- 全屏游戏：陪战模式
- 用 AI 工具：Claude、WorkBuddy、ChatGPT、Gemini、DeepSeek、Kimi、豆包、Cursor、Copilot、Codex、Antigravity、Windsurf、Trae、Qoder 共 14 款，各有专属角标和提示语
- 办公与文档（Word、Excel、PowerPoint、WPS、XMind、Outlook / 网易邮箱大师等邮箱与在线文档）：金丝眼镜、条纹领带、2.5D 文件夹、专属角标与 25 分钟文档 `Ctrl+S` 提醒
- 做设计（Photoshop、Figma、Premiere、剪映等）：戴贝雷帽、拿 2.5D 调色盘
- 做 CAD / 3D（AutoCAD、SolidWorks、Blender、中望、浩辰等）：戴安全帽、抱 2.5D 蓝图卷，连续工作 25 分钟还会提醒你按 `Ctrl+S`
- 写代码：戴上专注小眼镜，耳边亮起编辑器专属角标——VS Code、Visual Studio、JetBrains、终端各有一款

**实时互动**

- 敲键、点鼠标，小猫的爪子实时跟上；打字太快它会流汗、暴走
- 把指针停在猫头上就能抚摸（揉太快它会不耐烦）；长按 0.2 秒，它会侧身抱住键鼠让你拖动
- 输入密码时防偷窥：小猫闭眼停爪，键盘上盖一层磨砂防窥罩，敲什么都不显示

**手柄模式**

- 支持 Xbox 手柄（XInput）和 PS5 DualSense（原生 HID，不需要 DS4Windows）
- 自动模式：检测到手柄操作就切过去，闲置后切回键盘；托盘菜单也可手动锁定
- 按键、摇杆、扳机都有对应的爪子动作

**陪伴与关怀**

- 12 种自然小动作：3/4 视角大伸懒腰、飞机耳哈欠、慢眨眼飞吻、踩奶、揣手手、舔爪洗脸、玩 2.5D 毛线球、推 2.5D 水杯、抓虫、抖耳、发呆看浮尘、趴睡
- 饭点提醒：到点举着 2.5D 小鱼干饭碗喊你吃饭，午饭、晚饭时间可分钟级微调或手动输入，文案可自定义
- 久坐提醒：预设档位或 0–180 分钟手输，提醒你举起冰块柠檬水杯喝水或伸懒腰；离开座位 5 分钟自动清零

**桌面与系统**

- 键鼠成套搭配：5 款键盘 + 5 款鼠标，含苹果妙控极简、经典奶油复古、薄荷打字机、冰蓝电竞霓虹、胡桃原木暖棕
- 原生 VSync 高刷动画，适配 60 / 120 / 144+ Hz
- 老板键 `Ctrl+Alt+H` 全局隐藏 / 呼出；穿透模式下按住 `Alt` 可临时抓取拖动
- 全屏游戏、视频、投屏时可自动隐身；设置里能看今日敲键统计；支持开机自启
- 右键小猫打开「小猫大小」，1%–200% 连续缩放，百分比也可直接输入

## 与上游的关系

- 本项目基于上游的 MIT 授权代码，感谢原作者 liangcyprus855-ship-it 打下的底子（原始黑猫、桌子和基础互动都来自上游）。
- 自 v1.6 起，本 fork 独立开发、独立发布，不再与上游同步代码；上游的后续更新不会自动进入这里。
- 手柄模式已通过 [PR #2](https://github.com/liangcyprus855-ship-it/keyboard-cat-desktop/pull/2) 回馈上游，等待上游审阅。
- macOS 源码（`macos/`）保留上游版本，本 fork 的新功能均为 Windows 版，发布包也只含 Windows。

## 从源码构建

请在仓库根目录运行对应命令。

| 平台 | 准备 | 构建命令 |
| --- | --- | --- |
| Windows 10 / 11 | .NET Framework 4.8 和 NSIS 3 | `powershell -File .\windows\build.ps1` |
| macOS | Xcode 命令行工具 | `bash macos/build.sh` |

[Windows 源码](windows/) · [macOS 源码](macos/) · [美术资源导出工具](art-tools/) · [手柄模式说明](docs/GAMEPAD.md) · [更新日志](CHANGELOG.md) · [MIT 许可证](LICENSE)
