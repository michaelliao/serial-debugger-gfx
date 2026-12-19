<a name="English"></a>

English | [中文](#中文)

# Serial Debugger Gfx

A lightweight Windows serial communication debugging tool. Supports sending commands through the serial port to control DDR-based HDMI video and audio transmission.

![img](app.png)

## Features

- Open/close any available COM port with one click, and configurable baud rate, data bits, parity, stop bits, encoding, and newline;
- Set text mode and send text to DDR through serial port;
- Set graphics mode and send images to DDR via serial port;
- Send audio to DDR via serial port and play audio via HDMI;
- CRC-protected commands: every command carries a 4-byte CRC-32 (MPEG-2) trailer, so bit errors on the wire are caught by the device. If the reply is `FF` (CRC mismatch) or `FE` (partial command), the same command is resent automatically, up to 20 attempts in total before the transfer is aborted.

## Requirements

Windows 10 / 11

## Download Release

The compiled binary can be downloaded from [Github](https://github.com/michaelliao/serial-debugger-gfx/releases/latest).

## Build from Source

```
git clone https://github.com/michaelliao/serial-debugger-gfx.git
cd serial-debugger
dotnet build -c Release
```

The compiled binary is placed under `bin\Release\net10.0-windows`. This is a framework-dependent build — it needs the .NET 10 runtime installed on the target machine.

To run from source:

```
dotnet run
```

## Release a Standalone Build

To produce a single self-contained folder that runs on any Windows 10/11 machine without the .NET runtime installed:

```
dotnet publish -c Release -r win-x64 --self-contained -o publish
```

Output goes to `publish`. Trimming is enabled for Release, so the bundle is around 40 MB (versus ~110 MB untrimmed).

<a name="中文"></a>

[English](#English) | 中文

# 串口调试助手Gfx版（Serial Debugger Gfx）

一款轻量级 Windows 串口通信调试工具。支持通过串口发送命令，控制基于 DDR 的 HDMI 视频和音频传输。

![img](app.png)

## 功能

- 一键打开或关闭任意可用的 COM 串口，可配置波特率、数据位、校验位、停止位、字符编码和换行符；
- 设置字符模式，将文本通过串口发送至 DDR；
- 设置图形模式，将图像通过串口发送至 DDR；
- 将音频通过串口发送至 DDR 并通过 HDMI 播放音频；
- 命令带 CRC 校验：每条命令追加 4 字节 CRC-32（MPEG-2）校验码，设备端可检测线路上的位错误。若返回值为 `FF`（CRC 校验失败）或 `FE`（帧不完整），将自动重发同一命令，最多重试 20 次，仍失败则报错终止。

## 系统要求

Windows 10 / 11

## 下载发布版本

编译好的程序可以从 [GitHub Releases](https://github.com/michaelliao/serial-debugger-gfx/releases/latest) 下载。

## 从源代码构建

```
git clone https://github.com/michaelliao/serial-debugger-gfx.git
cd serial-debugger
dotnet build -c Release
```

编译生成的程序位于 `bin\Release\net10.0-windows` 目录下。这是一个依赖框架的构建版本，因此目标机器必须安装 .NET 10 运行时。

从源代码直接运行：

```
dotnet run
```

## 发布独立运行版本

如果希望生成一个完整的独立目录，使程序可以在未安装 .NET 运行时的 Windows 10/11 机器上运行，可以执行：

```
dotnet publish -c Release -r win-x64 --self-contained -o publish
```

输出文件位于 publish 目录。Release 构建启用了程序集裁剪，因此整个发布包大小约为 40 MB（未裁剪时约为 110 MB）。
