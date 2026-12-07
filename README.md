# PlantCareSystem 🪴

一个基于 **.NET 8 WinForms** 的桌面端盆栽养护管理系统，支持盆栽信息管理、养护记录追踪、定时提醒等功能。

---

## 技术栈

| 类别 | 技术 |
|------|------|
| 框架 | .NET 8 (Windows Forms) |
| 语言 | C# |
| 数据库 | MySQL 8.x |
| 缓存 | Redis（可选，用于验证码等场景） |
| 对象存储 | 阿里云 OSS（盆栽图片上传） |
| ORM | 手写 SQL + DAL 分层（MySqlConnector） |
| 验证码 | 本地 Captcha |

## 功能特性

- 🔐 **用户系统** — 注册 / 登录（MD5 密码 + 图形验证码）
- 🌱 **盆栽管理** — 新增、编辑、删除、查看个人盆栽，支持图片上传
- 📝 **养护记录** — 浇水、施肥、修剪、换盆等操作的完整历史记录
- ⏰ **定时提醒** — 为每盆植物配置浇水 / 施肥提醒时间，到达时间自动弹窗并播放提示音
- 📊 **首页仪表盘** — 我的盆栽总数、近期养护统计等概览

## 项目结构

```
PlantCareSystem/
├── BLL/              # 业务逻辑层
├── DAL/              # 数据访问层
├── DTO/              # 数据传输对象
├── Models/           # 实体模型
├── Utils/            # 工具类（DBHelper、MD5、OSS、验证码、Redis 等）
├── Images/           # 项目用到的图片资源
├── Sound/            # 提醒提示音
├── database/
│   └── init.sql      # 数据库建库建表 & 示例数据脚本
├── App.config        # 配置文件（数据库、Redis、OSS 连接串）
├── PlantCareSystem.sln
└── PlantCareSystem.csproj
```

## 快速开始

### 1. 环境要求

- [.NET 8 SDK](https://dotnet.microsoft.com/download)（Windows）
- [MySQL 8.x](https://dev.mysql.com/downloads/)
- [Redis](https://redis.io/download)（可选，未开启时请将 `App.config` 中 `UseRedis` 设为 `false`）

### 2. 初始化数据库

在 MySQL 客户端中直接执行：

```bash
mysql -u root -p < database/init.sql
```

脚本会自动完成：创建 `plant_care_db` 数据库 → 创建 4 张表 → 插入示例数据。

### 3. 修改配置

打开 `App.config`，替换以下占位符：

```xml
<appSettings>
  <!-- MySQL -->
  <add key="connStr" value="server=localhost;database=plant_care_db;user=你的用户名;password=你的密码;charset=utf8mb4;" />

  <!-- Redis（可选，不需要可将 UseRedis 置为 false） -->
  <add key="RedisConn" value="127.0.0.1:6379" />
  <add key="UseRedis" value="true" />

  <!-- 阿里云 OSS（图片上传用，不需要可在图片上传逻辑中自行改造） -->
  <add key="OssEndpoint" value="oss-cn-hangzhou.aliyuncs.com" />
  <add key="OssAccessKeyId" value="你的AccessKeyId" />
  <add key="OssAccessKeySecret" value="你的AccessKeySecret" />
  <add key="OssBucketName" value="你的bucket名称" />
</appSettings>
```

### 4. 运行项目

```bash
dotnet restore
dotnet run
```

或用 Visual Studio 2022 / Rider 打开 `PlantCareSystem.sln` 直接按 F5。

## 测试账号

| 用户名 | 密码 |
|--------|------|
| admin  | 123456 |

## 数据库表一览

| 表名 | 说明 |
|------|------|
| `user_info` | 系统用户 |
| `plants` | 盆栽基础信息 |
| `maintain_records` | 养护操作记录 |
| `remind_settings` | 定时提醒配置 |

完整建表语句及外键关系见 [database/init.sql](database/init.sql)。

## NuGet 依赖

| 包 | 版本 | 用途 |
|----|------|------|
| `MySqlConnector` | 2.6.2 | MySQL 连接 |
| `AlibabaCloud.OSS.V2` | 0.3.0 | 阿里云 OSS |
| `StackExchange.Redis` | 3.4.35 | Redis 缓存 |
| `System.Configuration.ConfigurationManager` | 10.0.14 | 读取 App.config |

## License

MIT
