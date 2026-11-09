using Camera;
using Lmi3d.GoSdk;
using Lmi3d.Zen;
using System;
using System.IO;
using System.Linq;

/// <summary>
/// LMI 回归检查入口的连接错误检查部分，验证状态码说明和失败设备定位，不访问真实设备。
/// 与其他 Program 分部共享断言、模拟设备和调用记录；仅按 Main 的顺序串行运行。
/// </summary>
internal static partial class Program
{
    /// <summary>
    /// 检查 SDK 原始名称、编号、IP、失败步骤及清理异常在连接错误转换后仍然可见。
    /// 覆盖常见状态和未知状态，避免将通用错误误诊为网络或设备占用问题。
    /// </summary>
    /// <remarks>
    /// 需在 NativeSmoke 初始化 SDK 后运行；仅创建异常，不创建相机或网络连接。
    /// 断言失败通过 Check 抛出异常，由 Main 报告；不修改全局相机参数或文件。
    /// </remarks>
    private static void ConnectionErrorDetails()
    {
        foreach (var item in new[] {
            new { Code = KStatus.ErrorNotFound, Text = "未找到目标设备" },
            new { Code = KStatus.ErrorTimeout, Text = "通信超时" },
            new { Code = KStatus.ErrorNetwork, Text = "网络资源异常" },
            new { Code = KStatus.ErrorVersion, Text = "版本不兼容" },
            new { Code = KStatus.ErrorBusy, Text = "忙状态" },
            new { Code = KStatus.ErrorState, Text = "状态不允许" } })
        {
            var original = new KException(item.Code);
            var error = LmiDevice.BuildConnectionException("192.168.1.10", "按 IP 查找相机", original, null);
            Check(error.Message.Contains("192.168.1.10") && error.Message.Contains("按 IP 查找相机") &&
                error.Message.Contains(original.Message) && error.Message.Contains(item.Code.ToString()) && error.Message.Contains(item.Text),
                "连接错误缺少原始状态、失败步骤或中文排查方向。");
            Check(object.ReferenceEquals(error.InnerException, original), "连接错误未保留原始异常。");
        }
        var cause = new KException(KStatus.ErrorNotFound);
        var cleanup = new IOException("测试资源释放失败");
        var combined = LmiDevice.BuildConnectionException("192.168.1.11", "建立相机控制连接", cause, cleanup);
        Check(combined.Message.Contains(cause.Message) && combined.Message.Contains(cleanup.Message) &&
            object.ReferenceEquals(combined.InnerException, cause) && object.ReferenceEquals(combined.Data["CleanupException"], cleanup),
            "清理错误遮蔽了最初的连接错误。");
        var ordinary = new InvalidOperationException("测试非 SDK 错误");
        var ordinaryResult = LmiDevice.BuildConnectionException(null, "初始化 GoSDK 运行库", ordinary, null);
        Check(ordinaryResult.Message.Contains(ordinary.Message) && !ordinaryResult.Message.Contains("未找到目标设备"),
            "非 SDK 错误被错误解释为设备未发现。");
        var unknown = new KException(KStatus.ErrorCommand);
        Check(LmiDevice.BuildConnectionException("192.168.1.10", "建立相机控制连接", unknown, null).Message.Contains(unknown.Message),
            "未知映射状态丢失了 SDK 原始信息。");
        Throws(() => LmiDevice.BuildConnectionException(null, null, null, null));
    }

    /// <summary>
    /// 使用模拟设备验证单相机 A 或双相机 B 连接失败时，错误指出正确的相机和地址，且回滚所有实例。
    /// 同时检查失败连接没有下发参数、触发采集或发布图像。
    /// </summary>
    /// <remarks>
    /// 仅在 STA 测试主线程串行运行，共享 calls 记录；不使用真实 SDK 连接。
    /// 各实例在失败回滚及 finally 中关闭，断言异常由测试入口报告。
    /// </remarks>
    private static void ConnectionErrorContext()
    {
        foreach (bool two in new[] { false, true })
        {
            calls.Clear();
            var a = new Fake("A") { FailOpen = !two };
            var b = new Fake("B") { FailOpen = true };
            var cam = two ? Camera(a, b) : Camera(a);
            cam.SubParam.IsTwo = two;
            try
            {
                Check(!cam.Open(), "模拟连接失败被错误报告为成功。");
                Check(cam.ErrMsg.Contains(two ? "相机 B" : "相机 A") && cam.ErrMsg.Contains(two ? cam.Param.Ip1 : cam.Param.Ip0) &&
                    cam.ErrMsg.Contains("open failure"), "连接错误未指出正确的设备或丢失原始原因。");
                Check(!cam.IsConnect && !cam.IsAcquiring && a.Disposed && (!two || b.Disposed) && cam.GetHeightImage(0) == null,
                    "失败连接未完整回滚或暴露了旧数据。");
                Check(!calls.Any(x => x.EndsWith(".configure") || x.EndsWith(".arm") || x.EndsWith(".trigger")),
                    "失败的连接操作意外应用了参数或启动了采集。");
            }
            finally { cam.Close(); }
        }
    }

    /// <summary>
    /// 通过发现快照验证独立设备、物理 IP 映射的加速设备、同主机多设备及歧义拒绝规则。
    /// 加速目标必须优先按物理 IP 识别，不将同主机其他设备或普通虚拟设备误当作目标相机。
    /// </summary>
    /// <remarks>只运行地址选择逻辑，不连接网络或修改配置；错误及边界输入由断言验证。</remarks>
    private static void AcceleratedSensorSelection()
    {
        var direct = new LmiDiscoveryEntry { Id = 1, Address = "192.168.1.10" };
        var acceleratedA = new LmiDiscoveryEntry { Id = 2, Address = "192.168.1.11", PhysicalAddress = "192.168.1.10", IsAccelerated = true };
        var acceleratedB = new LmiDiscoveryEntry { Id = 3, Address = "192.168.1.11", PhysicalAddress = "192.168.1.12", IsAccelerated = true };
        Check(LmiDevice.SelectSensorIndex("192.168.1.10", new[] { direct }) == 0, "直连 IP 选择发生回归。");
        Check(LmiDevice.SelectSensorIndex("192.168.1.10", new[] { acceleratedB, acceleratedA }) == 1, "物理 IP 未匹配到正确加速设备。");
        Check(LmiDevice.SelectSensorIndex("192.168.1.12", new[] { acceleratedB, acceleratedA }) == 0, "同主机的 B 相机与 A 混淆。");
        Check(LmiDevice.SelectSensorIndex("192.168.1.11", new[] { acceleratedA }) == 0, "唯一加速通信 IP 不能使用。");
        Check(LmiDevice.SelectSensorIndex("192.168.1.10", new[] { direct, acceleratedA }) == 1, "物理 IP 同时有旧直连条目时未优先选择加速目标。");
        Check(ReadFailure(() => LmiDevice.SelectSensorIndex("192.168.1.11", new[] { acceleratedA, acceleratedB })).Contains("物理 IP"),
            "共用加速 IP 的多个目标被随意选取。");
        var repeated = new LmiDiscoveryEntry { Id = 4, Address = "192.168.1.20", PhysicalAddress = "192.168.1.10", IsAccelerated = true };
        Check(ReadFailure(() => LmiDevice.SelectSensorIndex("192.168.1.10", new[] { acceleratedA, repeated })).Contains("相同物理 IP"),
            "重复加速物理 IP 未拒绝。");
        Check(LmiDevice.SelectSensorIndex("192.168.1.99", new[] { direct, acceleratedA }) == -1 &&
            LmiDevice.SelectSensorIndex("192.168.1.10", new LmiDiscoveryEntry[0]) == -1, "未发现目标返回了错误设备。");
        var virtualEntry = new LmiDiscoveryEntry { Id = 5, Address = "127.0.0.1", PhysicalAddress = "192.168.1.10" };
        Check(LmiDevice.SelectSensorIndex("192.168.1.10", new[] { virtualEntry }) == -1, "普通虚拟设备被误当作加速相机。");
        Throws(() => LmiDevice.SelectSensorIndex(null, new[] { direct }));
        Throws(() => LmiDevice.SelectSensorIndex("192.168.1.10", null));
        Throws(() => LmiDevice.SelectSensorIndex("192.168.1.10", new LmiDiscoveryEntry[] { null }));
    }

    /// <summary>
    /// 在禁用自动发现的空 GoSystem 上验证实际 SDK 列表读取及未找到目标时的详细错误和锁释放。
    /// 连续执行两次，确认第一次异常后仍可再次访问状态锁。
    /// </summary>
    /// <remarks>
    /// 需在 SDK 初始化后运行；不启用自动发现，不连接设备。
    /// using 负责释放本用例创建的 GoSystem，断言失败由 Main 报告。
    /// </remarks>
    private static void EmptySensorDiscovery()
    {
        using (var owner = new GoSystem(false))
        {
            for (int i = 0; i < 2; i++)
            {
                string info = "尚未读取";
                string message = ReadFailure(() => LmiDevice.FindSensor(owner, "192.168.1.10", out info));
                Check(message.Contains("-999") && message.Contains("192.168.1.10") && message.Contains("无设备") && message.Contains("Accelerator") && info == "",
                    "未发现设备的错误缺少 SDK 原始编号、目标或发现信息。");
            }
        }
    }

    /// <summary>
    /// 模拟不同逻辑 IP 实际指向同一序列号的 A/B，验证连接回滚且不开始采集。
    /// 再使用不同序列号验证正常双相机不受影响。
    /// </summary>
    /// <remarks>不连接真实设备；各模拟连接在 finally 中关闭，共享调用记录仅串行访问。</remarks>
    private static void DuplicateSensorConnection()
    {
        foreach (bool duplicate in new[] { true, false })
        {
            var a = new Fake("A") { SensorId = 81828 };
            var b = new Fake("B") { SensorId = duplicate ? 81828u : 81829u };
            var cam = Camera(a, b); cam.SubParam.IsTwo = true;
            try
            {
                Check(cam.Open() != duplicate, "双相机身份检查结果不正确。");
                if (duplicate)
                    Check(cam.ErrMsg.Contains("同一台相机") && cam.ErrMsg.Contains("81828") && a.Disposed && b.Disposed && !cam.IsConnect,
                        "重复的物理设备未回滚或错误说明缺少序列号。");
                Check(!cam.IsAcquiring, "仅检查连接身份却启动了采集。");
            }
            finally { cam.Close(); }
        }
    }
}
