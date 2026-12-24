# 来源与许可

本项目在 5638 重新适配、复核；5602 的旧版本单独保留；不是上游官方发行。

0.2.0 多语言预览继续保留原有许可。日语核心区段的 1523 条初始同键候选另取自
LiX-Works/KsaUiLanguages 的 MIT 固定提交 `61779119c18c994b8bf59458d2979100c9855dc3`，
逐记录来源见 translations/multilingual/ja-JP/core.jsonl；其余新增记录为本项目独立翻译，
标记 AI 复核，尚非母语审校。KSP 1.12.5 多语言资源仅在本机作术语参考，未复制整套
KSP 词典或说明文字进入运行包；公开镜像来源与核对局限见 0.2.0 报告。

- 部分插件代码、初始 1625 条译文：LiX-Works/KsaUiLanguages，MIT，提交 `b504774158cc03b582a0e75bfe94330cb841f11d`。来源：https://github.com/LiX-Works/KsaUiLanguages 。保留 `LICENSES/KsaUiLanguages-MIT.txt`。上游旧版本验证不构成本项目验证。
- 加载器：StarMap 0.5.4，MIT。来源：https://github.com/StarMapLoader/StarMap/releases/tag/0.5.4 。下载 ZIP SHA-256：`bcf14ac68dfb6558152586fd98776fc5013006a0406c37792f5f6afcf0561366`。保留 `LICENSES/StarMap-MIT.txt`。
- StarMap 便携包随附 Microsoft.Extensions.DependencyInjection 与 Abstractions 10.0.14。两份 DLL 与 NuGet 包的 net10.0 文件一致。许可证为 MIT，随包保留 Microsoft 的许可证和第三方声明。 [DependencyInjection](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/10.0.14) · [Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/10.0.14)
- Harmony：随该 StarMap 包中的 `0Harmony.dll`，MIT，保留 `LICENSES/Harmony-MIT.txt`。
- 字体：Google Noto Sans SC，SIL OFL 1.1。源文件 SHA-256：`a3041811a78c361b1de50f953c805e0244951c21c5bd412f7232ef0d899af0da`。来源：https://github.com/google/fonts/tree/main/ofl/notosanssc 。生成字体已重新命名家族，保留版权、字体许可证和来源记录。
- 社区目录截图 `ecosystem/media/ksa-chinese-hud-v2.jpg`：由 kuxiaowo 提供并选定，游戏画面与资产归 Kitten Space Agency / RocketWerkz 及相应权利人。独立展示说明为 `LicenseRef-KSA-Screenshot`，见 `LICENSES/KSA-Screenshot.txt`；不将游戏画面重新授权为 MIT。
- KSA 本体 DLL、Core 文件、反编译源码、KSP 字典只作本机检查或术语参考，不在发行包和源码包中分发。

运行需要已安装的 Microsoft .NET 10 x64 Runtime；本包不包含 .NET 安装器、SDK 或游戏运行时。

## 6067

Simplified Chinese translation decisions and the initial 6067 compatibility changes are adapted from [cxxy161's KSA-CHINESE PR #19](https://github.com/kuxiaowo/KSA-CHINESE/pull/19) at `085f5a6bfb952c033742d97bea7b9e2b80f4cebd` under the project's MIT license. The contributor credits DS for code and Hydregen for secondary review. The Windows fingerprint, display inventory, additional translations and tests are maintained separately here.
