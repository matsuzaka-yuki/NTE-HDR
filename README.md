<div align="center">

<img src="NTE-HDR/Assets/icon.png" width="128" height="128" alt="NTE-HDR Logo"/>

# NTE-HDR

异环（Neverness to Everness）HDR 快捷注入工具

![Platform](https://img.shields.io/badge/Platform-Windows-0078D7?style=flat-square&logo=Windows)
![Language](https://img.shields.io/badge/Language-C%23%20%2F%20WPF-9B4F96?style=flat-square)
![License](https://img.shields.io/github/license/matsuzaka-yuki/NTE-HDR?style=flat-square)

</div>

---

## 功能

- 一键开关 HDR，改写 Engine.ini 配置
- 亮度参数可调（峰值亮度 / UI 亮度 / 中间亮度）
- 文件锁定：写入后设为只读，防止游戏回滚配置
- 支持自定义 Engine.ini 路径，设置自动保存
- 可选 RenoDX 插件注入（d3d12.dll + 配置写入）
- 自动部署游戏根目录，一键开启/关闭
- 内嵌字体，黑白风格 UI

## 📖 使用方法

1. 从 [Releases](../../releases) 下载最新版本
2. 以管理员身份运行 `NTEHDR.exe`（UAC 会自动弹窗）
3. 确认 `Engine.ini` 路径正确（默认已填入游戏引擎路径）
4. 调整 HDR 参数，点击「开启 HDR」
5. 建议开启「文件锁定」防止游戏重置配置

### 默认路径

```
%LocalAppData%\HT\Saved\Config\Windows\Engine.ini
```

### HDR 配置内容

开启后会在 `Engine.ini` 中写入以下内容：

```ini
[SystemSettings]
r.AllowHDR=1
r.HDR.EnableHDROutput=1
r.HDR.Display.OutputDevice=3
r.HDR.Display.ColorGamut=2
r.HDR.UI.CompositeMode=1

[/Script/Engine.RendererSettings]
r.HDR.EnableHDROutput=1
r.HDR.UI.Level=1.0
r.HDR.Display.MaxLuminance=1000
r.HDR.Display.MidLuminance=18
r.LUT.UpdateEveryFrame=1
```

## ⚙️ 参数说明

| 参数 | 默认值 | 范围 | 说明 |
|------|--------|------|------|
| 峰值亮度 (MaxLuminance) | 1000 | 400–10000 | 显示设备峰值亮度（nits） |
| UI 亮度 (UI.Level) | 1.0 | 0.1–3.0 | HUD/UI 元素亮度等级 |
| 中间亮度 (MidLuminance) | 18 | 1–100 | HDR 中间灰阶亮度 |

---

## 💡 RenoDX 插件（可选功能）

本工具内置 RenoDX 插件注入功能，可为异环提供更多 HDR 调节选项（峰值亮度、对比度、饱和度等）。

### 快速开始

1. 在工具界面找到 **RenoDX 插件** 卡片，打开开关
2. 点击 📂 按钮，**选择游戏根目录**（即 `HTGame.exe` 所在文件夹，默认路径为 `E:\Neverness to Everness\Client\WindowsNoEditor\HT\Binaries\Win64`）
3. 工具会自动完成以下操作：
   - ✅ 将 `d3d12.dll` 和 `renodx-ue-extended.addon64` 复制到游戏目录
4. 启动游戏

### 首次配置（进游戏后）

> RenoDX 使用 ReShade 界面，进游戏后按 **`Home`** 键呼出菜单。

**初次启动会黑屏，请按以下步骤操作：**

1. 进游戏后黑屏，按 **`Home`** 键打开 ReShade 界面
2. 找到 **RenoDX** 选项框，进入 RenoDX 设置
3. 将 **Settings Mod** 改为 **`Advanced`**
4. 找到 **Upgrade Path**，将其设置为 **`Off`**
5. **重启游戏**

### 调参指南

再次进入游戏后按 **`Home`** 呼出 RenoDX 菜单，推荐如下调整：

| 参数 | 推荐值 | 说明 |
|------|--------|------|
| **Peak Brightness** | 显示器峰值亮度 | 例如 400 / 600 / 1000 nits |
| **Game Brightness** | 默认即可 | 全局亮度，按个人喜好调整 |
| **SDR EOTF Emulation** | `Off` | 建议关闭 |
| **Highlights** | 60（可选） | 嫌高光和技能特效不够亮可拉高 |
| **Contrast** | 按喜好 | 对比度 |
| **Saturation** | 按喜好 | 饱和度 |

> 以上参数仅需配置一次，保存后后续启动无需重复设置。

### 注意事项

- RenoDX 插件与工具本身的 HDR 注入功能**独立运行**，可组合使用
- 如需还原，关闭 RenoDX 开关即可自动删除文件（Engine.ini 配置建议手动清理）

## 🛠️ 从源码构建

**环境要求：** .NET 8 SDK

```bash
git clone https://github.com/matsuzaka-yuki/NTE-HDR.git
cd NTE-HDR/NTE-HDR
dotnet build
```

**发布为单文件 exe：**

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ../publish
```

## ⚠️ 免责声明

本工具仅修改游戏引擎配置文件中的 HDR 相关注册项，不修改任何游戏核心文件、内存数据或网络通信。使用本工具产生的任何问题，均与本项目及开发者无关。

## 📄 开源许可

本项目基于 [MIT License](LICENSE) 开源。
