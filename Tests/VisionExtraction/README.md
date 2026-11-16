# 字符检测框回归验证

本测试使用真实 HALCON 合成图，不连接相机，不写生产模板。覆盖不等尺寸和不等间距、逐帧变化、面积上下限、开闭运算、孔洞填充、对称外扩、边界裁剪、重叠框区域隔离、数量异常、固定及动态阈值、单字符、左右字偏豁免、XML 兼容及界面参数绑定。

在仓库根目录通过 PowerShell 执行。需要 Visual Studio 2022、.NET Framework 4.8 和可运行的 HALCON 环境。生成物均写入本测试的 artifacts 目录，不覆盖生产输出文件。

```powershell
$buildTool = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\amd64\MSBuild.exe'
New-Item -ItemType Directory -Force -Path 'Tests\VisionExtraction\artifacts' | Out-Null
Copy-Item -LiteralPath '输出文件\Camera.dll','输出文件\CommonClass.dll' -Destination 'Tests\VisionExtraction\artifacts'
& $buildTool 'Vision\VisionLin.csproj' /t:Build /p:Configuration=Debug /p:Platform=x64 /p:BuildProjectReferences=false /p:OutputPath=..\Tests\VisionExtraction\artifacts\ /p:GenerateResourceMSBuildArchitecture=CurrentArchitecture /p:GenerateResourceMSBuildRuntime=CurrentRuntime /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw '视觉项目编译失败' }
& $buildTool 'Tests\VisionExtraction\VisionExtraction.Tests.csproj' /t:Build /p:Configuration=Debug /p:Platform=x64 /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw '回归测试编译失败' }
& '.\Tests\VisionExtraction\artifacts\VisionExtraction.Tests.exe'
if ($LASTEXITCODE -ne 0) { throw '回归测试失败' }
```

可额外向测试程序传入一个 PNG 绝对路径，输出独立框模式设置页预览；目标目录须事先存在。实际产品需在提取页选择独立模式，调节面积上下限和形态学参数，点击“自动分割”建立首尾标准参考中心后保存。后续“运行”和正式检测仅逐帧生成框，不重新学习标准参考线。

独立模式的面积筛选包含上下边界，筛选后数量须与“数量”一致，否则报告分割异常。水平和垂直扩展分别表示每一侧外扩的像素数。独立模式只关闭逐字符左右字偏判定，上下字偏、字距、整体偏移和其他检测仍保留。
