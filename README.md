# Career Life - Unity 客户端

职场人生游戏的 Unity 前端实现。

## 项目结构

```
Assets/
├── Scripts/
│   ├── Core/           # 核心框架 (GameManager, SceneLoader, Events)
│   ├── Data/           # 数据层 (GameState, Models)
│   ├── Services/       # 服务层 (API, SaveService, StockMarket, JobHunt)
│   ├── UI/             # UI 控制器
│   │   ├── Common/     # 通用组件
│   │   └── Panels/     # 各面板
│   └── Scenes/         # 场景控制器
├── Prefabs/            # 预制体
├── Resources/          # 资源配置
└── Scenes/             # Unity 场景文件
```

## 开发环境

- Unity 2022.3 LTS
- .NET Standard 2.1
- TextMeshPro
- Newtonsoft.Json

## 场景列表

| 场景 | 功能 |
|------|------|
| Landing | 游戏首页/着陆页 |
| ResumeEdit | 简历编辑 |
| JobHunt | 求职主界面 |
| Interview | 面试场景 |
| Office | 2.5D 等距办公室 |
| Stock | 股票交易 |
| GameOver | 游戏结束 |

## 快速开始

1. 使用 Unity Hub 打开此项目
2. 导入 TextMeshPro 资源（首次打开时会提示）
3. 打开 `Scenes/Landing` 场景
4. 点击 Play 运行

## WebGL 构建

1. File -> Build Settings
2. 选择 WebGL 平台
3. Player Settings 中配置：
   - Compression Format: Gzip
   - Memory Size: 256MB
4. 点击 Build

## 后端 API

确保后端服务运行在正确的地址：
- 开发环境: `http://localhost:8000`
- 生产环境: 与前端同源部署

## 注意事项

- WebGL 有跨域限制，生产环境需要与后端同源部署
- 中文字体需要预生成 Atlas
- 存档使用 PlayerPrefs（WebGL 下为 IndexedDB）

## 从 Phaser.js 迁移

本项目从 TypeScript/Phaser.js 版本迁移而来：

| 原文件 | 对应 C# 文件 |
|--------|-------------|
| GameState.ts | Scripts/Data/GameState.cs |
| APIService.ts | Scripts/Services/APIService.cs |
| StockMarket.ts | Scripts/Services/StockMarket.cs |
| JobHuntSystem.ts | Scripts/Services/JobHuntSystem.cs |
| UIConfig.ts | Scripts/UI/UIConfig.cs |
| LandingScene.ts | Scripts/UI/Panels/LandingPanel.cs |
| JobHuntScene.ts | Scripts/UI/Panels/JobHuntPanel.cs |
| ImprovedOfficeScene.ts | Scripts/Scenes/OfficeSceneController.cs |
