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
[/Script/Engine.RendererSettings]
r.HDR.EnableHDROutput=1
r.HDR.UI.Level=1.0
r.HDR.Display.MaxLuminance=1000
r.HDR.Display.MidLuminance=18
```

## ⚙️ 参数说明

| 参数 | 默认值 | 范围 | 说明 |
|------|--------|------|------|
| 峰值亮度 (MaxLuminance) | 1000 | 400–10000 | 显示设备峰值亮度（nits） |
| UI 亮度 (UI.Level) | 1.0 | 0.1–3.0 | HUD/UI 元素亮度等级 |
| 中间亮度 (MidLuminance) | 18 | 1–100 | HDR 中间灰阶亮度 |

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
