using System.Diagnostics;
using YokiFrame.Tooling.Application.Services.Luban;

namespace YokiFrame.Tooling.Application.Tests.Luban;

/// <summary>验证 Luban 子进程的 .NET 运行时兼容策略和参数边界。</summary>
public sealed class LubanCommandRunnerTests
{
    /// <summary>.NET assembly 入口应通过 dotnet 启动，并允许跨 major 使用机器上较新的运行时。</summary>
    [Fact]
    public void CreateStartInfoRollsForwardDotnetAssemblyToNewerMajorRuntime()
    {
        ProcessStartInfo startInfo = LubanCommandRunner.CreateStartInfo(
            Path.Combine("Tools", "Luban", "Luban.dll"),
            Path.Combine("Luban", "MiniTemplate"),
            new[] { "-t", "client" });

        Assert.Equal("dotnet", startInfo.FileName);
        Assert.Equal("Major", startInfo.Environment["DOTNET_ROLL_FORWARD"]);
        Assert.Equal(
            new[] { Path.Combine("Tools", "Luban", "Luban.dll"), "-t", "client" },
            startInfo.ArgumentList);
    }

    /// <summary>直接启动 Luban apphost 时同样应带跨 major 运行时兼容环境。</summary>
    [Fact]
    public void CreateStartInfoRollsForwardExecutableToNewerMajorRuntime()
    {
        string executablePath = Path.Combine("Tools", "Luban", "Luban.exe");

        ProcessStartInfo startInfo = LubanCommandRunner.CreateStartInfo(
            executablePath,
            Path.Combine("Luban", "MiniTemplate"),
            Array.Empty<string>());

        Assert.Equal(executablePath, startInfo.FileName);
        Assert.Equal("Major", startInfo.Environment["DOTNET_ROLL_FORWARD"]);
        Assert.Empty(startInfo.ArgumentList);
    }
}
