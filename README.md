# NotePort - 端口备注管理工具

一个用于管理和备注 TCP 监听端口的 Windows 窗体应用程序。

## 功能特性

- **端口监控**：自动获取系统中所有处于监听状态的 TCP 端口
- **进程关联**：显示端口对应的进程 ID、进程名称和进程路径
- **备注管理**：为端口添加自定义备注，方便识别和管理
- **排序功能**：支持按任意列进行正序/逆序排序
- **右键复制**：右键菜单可快速复制单元格内容

## 系统要求

- Windows 操作系统
- .NET 10.0 Runtime

## 使用方法

1. 运行程序后，自动加载当前系统中所有监听状态的 TCP 端口
2. 在"备注"列中直接编辑，为端口添加说明
3. 点击"保存备注"按钮保存修改
4. 点击列标题可按该列排序
5. 右键单元格可复制内容

## 配置文件

备注信息保存在用户目录下的配置文件中：

```
C:\Users\<用户名>\.noteport.ini
```

配置文件格式：

```ini
[PortNotes]
Port80=Web服务器
Port3306=MySQL数据库
Port8080=Tomcat服务
```

## 编译

```bash
dotnet build
```

## 运行

```bash
dotnet run
```

## 项目结构

```
notePort/
├── Form1.cs              # 主窗体逻辑
├── Form1.Designer.cs     # 窗体界面设计
├── Program.cs            # 程序入口
├── PortInfo.cs           # 端口信息数据模型
├── PortService.cs        # 端口查询服务
├── IniFile.cs            # INI 文件读写
├── SortableBindingList.cs # 可排序的数据绑定列表
└── notePort.csproj       # 项目配置
```

