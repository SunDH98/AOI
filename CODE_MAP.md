# SDH-AOI 代码地图

## 1. 工程概况

- 技术栈：C# / .NET Framework 4.8 / WinForms。
- 视觉基础库：Halcon / HDevelop 风格算子封装，主要对象类型为 `HObject`、`HTuple`。
- 根解决方案：`D-COW.sln`，共 33 个项目。
- 主程序项目：`D-COW/D-AOISystem.csproj`，程序集 `D_AOISystem`，入口 `D-COW/Program.cs`。
- 源码规模：顶层 36 个源码目录，约 1,173 个 `.cs` 文件，约 43.6 万行，统计时已排除 `bin/obj`。
- 仓库根目录当前不是 Git 工作区。
- 根解决方案之外还有独立或历史工程：`Measurement`、`SecsGemSystem`、`OCRSystem`。

## 2. 主程序启动与运行主链

| 阶段 | 位置 | 说明 |
| --- | --- | --- |
| 进程入口 | `D-COW/Program.cs` | 单实例检查、全局异常捕获、启动 `MainForm`。 |
| 主界面 | `D-COW/MainForm.cs` | 创建 `Machine`，加载配置和配方，绑定各设备 UI 与启动按钮。 |
| 设备全局单例 | `D-COW/HW.cs` | 集中持有相机、扫码枪、运动卡、光控、TCP、机械手、OCR、预扫等对象，主配置为 `Param/MainConfig.xml`。 |
| 设备编排和业务门面 | `D-COW/Machine.cs` | 初始化 SECS、灯控、相机、TCP 机械手、Station、Aligner、OCR，处理扫描结果、离线和检测命令。 |
| 自动流程 | `D-COW/Auto.cs` | 封装 `DScriptPlus` 脚本执行、步进、定时器和上升沿逻辑。 |
| 全局数据与队列 | `D-COW/DataInfo/DataCenter.cs` | 原图队列、拍照位置队列、算法输入队列、存图队列和等待队列。 |
| 主流程状态标志 | `D-COW/DataInfo/Globe.cs` | 扫描完成、寻边完成、OCR 完成、扫码完成等状态。 |
| 图像数据载体 | `D-COW/DataInfo/DataType.cs` | `ImageDataConvert` 记录行列、相机、光路、路径、WaferID 和 Halcon 图。 |

### 2.1 线程与流水线

| 线程 | 文件 | 职责 |
| --- | --- | --- |
| 图像打标签 | `D-COW/ProcessThread/ImageMarkThread.cs` | 把原图与拍照位置绑定，按光路数分组后投递存图队列和算法队列。 |
| 图像处理 | `D-COW/ProcessThread/ImageProcessThread.cs` | 多线程消费图像组，调用 `VisionInspectPlat.StartAutoInspect`，把结果转成 `ChipInfo`，写单点 CSV。 |
| 运动扫描 | `D-COW/ProcessThread/MotionRunThread.cs` | 获取 WaferID、切换配方、控制扫描拍照、量测、生成结果文件。 |
| 主机/辅机结果汇聚 | `D-COW/ProcessThread/ResultCombian.cs` | 主机通过 TCP 收辅机结果，辅机读取图像路径并处理。 |

### 2.2 单颗晶粒检测调用链

`ImageProcessThread.ImageProcee` -> `VisionInspectPlat.StartAutoInspect` -> `StartMatch` -> 每个 `VisionInspectItem.StartDieItemInspect` -> `VisionInspectDieType.StartDieTypeInspect` -> `VisionInspectDie` 的区域 -> `CartoonRegion.StartDieInspect` -> 具体 `Meth_*.StartDieInspect`。

## 3. 功能模块地图

### 3.1 主程序和设备层

| 模块 | 项目/目录 | 关键文件 |
| --- | --- | --- |
| 主程序 | `D-COW/D-AOISystem.csproj` | `Program.cs`、`MainForm.cs`、`Machine.cs`、`HW.cs` |
| 界面收集和配方绑定 | `D-COW/FormCollector.cs` | 组合主窗体中的配方、报告、光控、图像显示等子窗体。 |
| 系统/基础/调试参数 | `D-COW/ParamType` | `BasicParam.cs`、`SystemParam.cs`、`DebugParam.cs` |
| 运动、取放、信号灯 | `D-COW/Device/MotionCardDevice.cs` | 初始化运动卡、IO、气缸、蜂鸣器、三色灯、回零、触发相机。 |
| TCP 服务器/客户端 | `D-COW/Device/TcpServer.cs`、`TcpClient.cs` | 主辅机通信、机械手通信、离线结果通信。 |
| 通用 XML 序列化 | `D-COW/Common/XMLSerializer.cs` | 本工程使用的参数文件读写。 |
| 通用文件/图像/性能工具 | `D-COW/Common` | `FileOperate.cs`、`ImageDataOperator.cs`、`Performance.cs`、`PrcoessQueue.cs` |

### 3.2 视觉检测核心

| 功能 | 文件 |
| --- | --- |
| 当前主视觉检测平台 | `InspectionSystem/NewMeths/VisionInspectPlat.cs` |
| 检测项 | `InspectionSystem/NewMeths/VisionInspectItem.cs` |
| 晶粒类型 | `InspectionSystem/NewMeths/VisionInspectDieType.cs` |
| 晶粒 | `InspectionSystem/NewMeths/VisionInspectDie.cs` |
| 卡通检测区域 | `InspectionSystem/NewMeths/CartoonRegion.cs` |
| 检测方法接口 | `InspectionSystem/NewMeths/InspectMeths/ICOTInspectMeth.cs` |
| 定位集合 | `InspectionSystem/NewMeths/VisionMatchs.cs` |
| 差异模板 | `InspectionSystem/NewMeths/VariationModelMeth.cs` |
| 检测结果模型 | `InspectionSystem/NewMeths/InspectResult.cs` |
| 瑕疵数据模型 | `InspectionSystem/NewMeths/IDefectRecord.cs` |
| 旧版/并行检测平台 | `InspectionSystem/NewMeths/COTInspectPlat.cs`、`COTInspectItem.cs` |

检测方法实现统一位于 `InspectionSystem/NewMeths/InspectMeths/`：

| 文件 | 用途 |
| --- | --- |
| `Meth_Threshold.cs` | 阈值瑕疵检测 |
| `Meth_VarThreshold.cs` | 动态阈值检测 |
| `Meth_CrystalLackOf.cs`、`Meth_CrystalLackOfThres.cs` | 磊缺检测 |
| `Meth_CrystalMore.cs` | 多晶检测 |
| `Meth_ColorDiff.cs` | 色差检测 |
| `Meth_DeepDefectCheck.cs`、`Meth_DeepThreshold.cs` | AI/深度瑕疵检测 |
| `Meth_Measure.cs`、`Meth_FitLC.cs` | 测量、拟合直线/圆/环 |
| `Meth_RegionCilp.cs`、`Meth_RegionComplete.cs` | 区域分割和完整性检测 |
| `Meth_EdgeSize.cs`、`Meth_MarginCheck.cs` | 边缘大小、边缘余量检测 |
| `Meth_DefectBreak.cs`、`Meth_BreakLine.cs` | 崩边、断线检测 |
| `Meth_ChipOffset.cs` | 晶粒偏移检测 |
| `Meth_LineThreshold.cs`、`Meth_ThinkLine.cs` | 线阈值、细线检测 |
| `Meth_Scratch.cs` | 划痕检测 |
| `Meth_Grainoutburst.cs` | 崩晶检测 |
| `Meth_CryCrack.cs`、`Meth_MicroCrack.cs` | 裂纹、微裂纹检测 |
| `Meth_CircleRing.cs` | 圆环检测 |
| `Meth_Roughness.cs` | 粗糙度检测 |
| `Meth_AreaClosure.cs` | 区域闭合检测 |
| `Meth_AfterTheSplitCutPath.cs` | 切割后路径检测 |
| `Meth_FindLine.cs` | 找线 |

公共算法基类：

| 文件 | 作用 |
| --- | --- |
| `Re_Threshold.cs` | 阈值类方法公共逻辑。 |
| `Re_VarThreshold.cs` | 动态阈值类方法公共逻辑。 |
| `Re_RegionLoca.cs` | 区域定位公共逻辑。 |

定位模型：

| 文件 | 作用 |
| --- | --- |
| `MatchMeths/MatchItem.cs` | 匹配项抽象类。 |
| `MatchMeths/MatchMeth.cs` | 形状匹配。 |
| `MatchMeths/NCCMatchMeth.cs` | NCC 匹配。 |
| `MatchMeths/MatchMeth1.cs` | 旧版匹配实现。 |
| `MatchMeths/MatchResultCol.cs` | 匹配结果集合。 |

### 3.3 量测

| 模块 | 位置 | 说明 |
| --- | --- | --- |
| 当前量测工程 | `MeasureSystem` | `MeasurePlat -> MeasureItem -> IMeasureMeth -> MeasureResult`。 |
| 量测平台 | `MeasureSystem/Models/MeasurePlat.cs` | 定位和量测入口。 |
| 量测项 | `MeasureSystem/Models/MeasureItem.cs` | 管理量测方法。 |
| 量测模型 | `MeasureSystem/Models/MeasureModelItem.cs` | 线、矩形、圆模型。 |
| 量测算法 | `MeasureSystem/Meths/` | `Meth_PositionOffset.cs`、`Meth_FitLineWidth.cs`、`Meth_LineToLineDis.cs`、`Meth_CircularMeasure.cs`、`Meth_CircleDistances.cs`、`Meth_CircularToCircularDist.cs`。 |
| 历史量测工程 | `Measurement` | 有多层重复目录，属于历史/演进版本；若修改线上功能，先确认是否实际使用。 |
| 主程序内的量测副本 | `D-COW/Function/Measure-0612` | 主程序旧量测功能，另有 `Function/backup/Measure20220309` 备份。 |

### 3.4 配方、Map 编辑和输出

| 模块 | 位置 | 关键类 |
| --- | --- | --- |
| 配方文件管理 | `RecipeManager` | `RecipeM.cs` 管理增删改复制和配方树；`ProjectManger.cs` 是配方项目管理窗体。 |
| 配方数据模型 | `RecipeLibrary/RecipeData.cs` | 单个配方总模型，包含光控、Wafer、对焦、旋转、相机、OCR、报告、合档参数。 |
| 配方参数细分 | `RecipeLibrary/Param/` | `RecipeBasicParam.cs`、`WaferParam.cs`、`AutoFocusParam.cs`、`AutoRotateCorrectParam.cs`、`ActiveFuctionParam.cs`。 |
| 配方模板 | `RecipeLibrary/RecipeParamModel.cs` | `Param/RecipeParamModel/*` 下的命名、上传和报告模板。 |
| 新配方向导 | `RecipeCreateHelper/CreateRecipeHelper.cs`、`RecipeHelperForm.cs` | 按阶段/步骤创建配方。 |
| Wafer Map 编辑 | `WaferEditor` | `MapSet/CMapEditor.cs`、`MapSet/CMapEditPlat.cs`、`MapSet/CMapSpotCheck.cs`。 |
| Map 数据核心 | `DataStructure/WaferMap.cs`、`ChipInfo.cs` | Map 行、列、Bin、缺陷信息。 |
| Map 文件读写 | `DataStructure/MapFileOperator.cs` | 检测 Map 和量测 Map 的 CSV 读写。 |
| Map 旋转 | `DataStructure/AngleRotate.cs` | 行列交换、镜像、90/180/270 度旋转。 |
| 输出报告主入口 | `OutReportManager/OutResultFileHelper.cs` | 根据报告、Probe 和量测配置输出所有需要的文件。 |
| 通用报告 | `OutReportManager/Report/` | `Report.cs`、`ScanReport.cs`、`UnionReport.cs`、`ProbeDataReport.cs`。 |
| Probe 文件读取和合档 | `OutReportManager/ProbeFile/` | `ProbeFile.cs`、`ComBineProbeFile.cs`、`CombineSelfFile.cs`、`NoCombineProbeFile.cs`。 |
| 客户 Map 数据修正 | `OutReportManager/MapFileFixDataType/` | 云田、京成、三安集成等客户格式适配。 |
| 合档校验 | `OutReportManager/ChipInfoCol.cs`、`CombineCheckParam.cs` | 主/辅 Map 比较、偏移、OK/NG 状态。 |
| 抽检 | `PublicFuctionMeth/CSpotCheckOp.cs` | 根据抽检配置计算行列分组。 |
| 命名规则 | `PublicFuctionMeth/GenMapNameAdd.cs` | Map 文件名后缀生成。 |
| 上传文件规则 | `PublicFuctionMeth/UpLoadDataFileParam.cs` | 输出文件类型、编码、上传路径和文件名规则。 |

### 3.5 相机、图像转换和光控

| 模块 | 位置 | 说明 |
| --- | --- | --- |
| 相机抽象 | `CameraManage/CameraBase.cs` | `Init/Open/TakePhoto/SoftTrigger/SetProperty` 等统一接口。 |
| 相机工厂 | `CameraManage/CameraManager.cs` | 按 `CameraTypeEnum` 创建厂商相机。 |
| 相机配置 | `CameraManage/CameraConfig.cs` | 分辨率、触发、像素当量等。 |
| 厂商实现 | `CameraManage/Basler/Basler.cs`、`DaHeng/DaHeng.cs`、`DaHua/DaHua.cs`、`DaHuaTL/DaHuaTL.cs`、`HIK/HIK.cs`、`HikTL/HikTL.cs`、`PointGrey/PointGrey.cs`、`Euresy/Euresy.cs`、`TransFlyer/TransFlyer.cs`、`TransFlyerForVieworks/TransFlyerForVieworks.cs` | 各厂商 SDK 适配。 |
| 相机工作流 | `CameraWorkOperator/CameraWorkOperator.cs` | 连续采集、单次采集、软触发、多光路顺序采集、相机补偿参数。 |
| 图像转换 | `ImageConvertCenter/ImageConvertHelper.cs` | 按相机索引做 Bayer/RGB/Gray 转换。 |
| 转换实现 | `ImageConvertCenter/ConvertType/` | `DaHuaConvert.cs`、`HikTLConvert.cs`。 |
| 光源控制器管理 | `OPTC/LightControlerManager.cs` | 管理多个 OPT 控制器。 |
| OPT 控制器 | `OPTC/OPTController.cs` | 光路分组、软触发、通道亮度、序列表。 |
| OPT 底层 API | `OPTC/OPTControllerAPI.cs` | P/Invoke 或厂商接口封装。 |
| 光控 UI | `OPTC/LightFormManager.cs`、`OPTCForm.cs` | 光源调试和配方绑定界面。 |

### 3.6 运动卡、机械手和附属设备

| 模块 | 位置 | 说明 |
| --- | --- | --- |
| 运动卡接口 | `MotionCard/IMotionCard.cs`、`IHomeOperator.cs` | 统一运动控制抽象。 |
| 运动卡管理 | `MotionCard/MotionCardManager.cs`、`MotionCardConfig.cs` | 选择卡类型、轴配置和参数。 |
| ADLink | `MotionCard/ADlink/`、`MotionCard/ADlink-E/` | ADLink 运动卡实现。 |
| Googol | `MotionCard/Googol/`、`MotionCard/Googol-E/` | 固高运动卡实现。 |
| Leadshine | `MotionCard/Leadshine/` | 雷赛运动卡实现。 |
| YMC | `MotionCard/YMC/` | YMC 运动卡实现。 |
| 机械手主控 | `RobotControl/Station.cs` | 料盒、Wafer、Mapping、MES 数据、流程状态。 |
| 机械手指令 | `RobotControl/Command.cs` | `GET/PUT/ROTATE/MAP/GRDY/PRDY` 等通信指令。 |
| 机械手 UI | `RobotControl/CassetteControl.cs`、`FormCassetCol.cs`、`CassetUI.cs` | 料盒和 Wafer 槽位交互。 |
| 自动运行控制器 | `RobotControl/AutoRunProcess/AutoRunControler.cs` | 工站状态机和流程等待。 |
| 寻边器抽象 | `Aligner/Aligner1.cs` | 统一寻边动作接口。 |
| 寻边器实现 | `Aligner/IAlignerType/` | `OldAligner.cs`、`HansAligner.cs`、`GazerAligner.cs`。 |
| 自动对焦 | `AutoFocusSystem/AutoFocusManage.cs`、`Focuser.cs` | 爬山法/趋势法对焦和焦点拟合。 |
| 焦点自动补偿 | `FocusPointAutoCheck/FoucsPointAutoCheckHelper.cs` | 定期检查 Z 轴焦点偏差。 |
| 光弱检测 | `LightWeakDetection/CImageGrayMonitor.cs` | 检测图像灰度/灯光衰减。 |
| 预扫平台 | `PrescanPlat/PrescanHelper.cs` | 找 Wafer、找角度、扫码、旋转 Wafer、生成扫描点。 |
| 预扫算法 | `PrescanPlat/FindWaferMeth.cs`、`FindAngleMeth.cs`、`MatchMeth.cs` | Wafer 轮廓、平边角度和匹配。 |
| 双相机标定 | `DualCameraCalibration/FormDoubleCameraJudge.cs` | 双相机位置偏差标定。 |
| 镜头转接器 | `LenAdapterSystem/LenAdapterManager.cs`、`Adapters/BaseAdapter.cs` | 转接镜/镜头切换设备。 |

### 3.7 OCR、扫码和通信

| 模块 | 位置 | 说明 |
| --- | --- | --- |
| OCR 管理 | `OCR/OCRManage.cs` | 上下相机 OCR 流程和记录。 |
| OCR 核心 | `OCR/Ocr.cs` | Halcon OCR 和 Deep OCR。 |
| OCR 参数 | `OCR/OCRManageParam.cs`、`OcrMethParam.cs` | 识别区域、替换字符、AI 模型参数。 |
| OCR 独立实验工程 | `OCRSystem` | 根解决方案外的 OCR 封装。 |
| 扫码枪抽象 | `ScannerFactory/Scanner.cs`、`ScannerManager.cs` | 统一扫码接口。 |
| 扫码枪实现 | `ScannerFactory/ScannerType/` | `DaHuaScanner.cs`、`HikScanner.cs`、`MTScanerCom.cs`、`ZebraUsb.cs`。 |
| 串口 | `CommunicationSerial/CSerialManage.cs` | 串口打开、收发、配置和事件。 |
| MES 文件读取统一入口 | `IntranetReader/ReaderManager.cs` | 按客户配置选择读取器和判断标准。 |
| MES 客户实现 | `IntranetReader/FileType/` | `SanAnReader.cs`、`XMQZReader.cs`、`HBSAReader.cs`、`NCZCReader.cs`、`QzMES.cs` 等。 |
| SECS/GEM 主封装 | `EquipSecsNet/数据/JngSecs.cs` | 主程序实际使用的 SECS 连接、变量、事件和状态上报。 |
| SECS/GEM 演示工程 | `SecsGemSystem` | 根解决方案外的独立封装/示例。 |
| 机台状态 | `MachineRunState/MachineStateHelper.cs` | 设备状态、生产状态、Wafer 记录、班次和计数。 |
| 机台班报 | `MachineRunState/OutReportType/` | 各客户的 `MachineReport` 子类。 |
| TCP/UDP 网络组件 | `RobotControl/NetWorkHelper/` | TCP 客户端/服务端、UDP 文件传输和序列化工具。 |

### 3.8 离线、辅检和复检

| 模块 | 位置 | 说明 |
| --- | --- | --- |
| Wafer 状态和生命周期 | `InspectDataSummary/WaferStatue.cs` | 保存运行状态、检测 Map、量测结果、图片列表和主辅机连接信息。 |
| Wafer 管理 | `InspectDataSummary/WaferManage.cs` | 待检/检测中/完成列表和 TCP 发送。 |
| 离线结果管理器 | `OutLineResultManager/OutLineResultHelper.cs` | 料盒和 Wafer 离线结果、状态、手动合档。 |
| 离线结果 UI | `OutLineResultManager/FormResultCol.cs` | 修改 WaferID、合档 Map、详情查看。 |
| 晶粒瑕疵复检 | `CryDefectReview/CryDefectReviewHelper.cs` | 加载缺陷记录、过滤、人工复检和重新分类。 |
| 深度学习复检 | `CryDefectReview/DeepClassicMeth.cs` | 缺陷分类推理。 |
| 辅检工站 | `SubInspectStation/SubStationHelper.cs` | 管理量测/直测/复检 Station。 |
| 工站抽象 | `SubInspectStation/Station/Station.cs` | `MeasureStation.cs`、`DirectMeasureStation.cs`、`ReviewStation.cs`。 |
| 辅检服务接口 | `SubInspectStation/Service/IReviewService.cs` | 复检服务抽象。 |

## 4. 关键数据模型和命名习惯

- `ChipInfo` 是检测结果和 Map 的基本单元，定义在 `DataStructure/ChipInfo.cs`。
- `WaferMap` 管理晶圆 Map 的二维索引和旋转，定义在 `DataStructure/WaferMap.cs`。
- `ResultDispInfo` 是输出报告前的聚合结果，定义在 `OutReportManager/ResultDispInfo.cs`。
- `WaferStatue` 是运行时单片状态对象，定义在 `InspectDataSummary/WaferStatue.cs`。
- `RecipeData` 是配方总模型，定义在 `RecipeLibrary/RecipeData.cs`。
- `ImageDataConvert` 是主程序图像流水线中的传输对象，定义在 `D-COW/DataInfo/DataType.cs`。

## 5. 快速定位方法

在仓库根目录执行以下命令可快速找到模块或类：

```powershell
# 查类定义
rg -n "class ClassName" -g "*.cs" -g "!**/bin/**" -g "!**/obj/**"

# 查方法调用
rg -n "MethodName\(" D-COW InspectionSystem MeasureSystem OutReportManager -g "*.cs"

# 列出某模块源码文件
rg --files InspectionSystem -g "*.cs" -g "!**/bin/**" -g "!**/obj/**"
```

常用功能到入口的快速索引：

| 想找什么 | 先看 |
| --- | --- |
| 开机初始化 | `D-COW/Machine.cs` 的 `StartUp`、`MacInit` |
| 自动运行脚本 | `D-COW/Auto.cs`、`D-COW/ScriptDebug.cs` |
| 图像处理多线程 | `D-COW/ProcessThread/ImageProcessThread.cs` |
| 扫描/拍照/运动流程 | `D-COW/ProcessThread/MotionRunThread.cs` |
| 单点视觉检测 | `InspectionSystem/NewMeths/VisionInspectPlat.cs` |
| 定位/匹配 | `InspectionSystem/NewMeths/VisionMatchs.cs`、`MatchMeths/` |
| 某个瑕疵检测算法 | `InspectionSystem/NewMeths/InspectMeths/Meth_*.cs` |
| 量测算法 | `MeasureSystem/Meths/Meth_*.cs` |
| 配方切换和保存 | `RecipeManager/RecipeM.cs`、`RecipeLibrary/RecipeData.cs` |
| Wafer Map 编辑 | `WaferEditor/MapSet/CMapEditor.cs` |
| 报告/上传/合档 | `OutReportManager/OutResultFileHelper.cs` |
| 相机问题 | `CameraManage/CameraManager.cs`、对应厂商目录 |
| 运动卡问题 | `MotionCard/MotionCardManager.cs`、对应厂商目录 |
| 机械手流程 | `RobotControl/Command.cs`、`RobotControl/Station.cs` |
| MES 读取 | `IntranetReader/ReaderManager.cs`、`IntranetReader/FileType/` |
| SECS/GEM | `EquipSecsNet/数据/JngSecs.cs` |
| 离线结果 | `OutLineResultManager/OutLineResultHelper.cs` |
| 辅检/复检 | `SubInspectStation/SubStationHelper.cs`、`CryDefectReview/CryDefectReviewHelper.cs` |

## 6. 需要特别注意的区域

- `D-COW/Function/backup/`、`D-COW/Function/backup/Measure20220309/`、`D-COW/Device/BackUp/` 和 `OutReportManager/backup/` 是历史备份，定位线上问题时应先排除这些文件。
- `Measurement` 目录存在多层重复项目结构，且不在根解决方案内，可能是旧量测版本。
- `InspectionSystem/NewMeths/COTInspectPlat.cs` 与 `VisionInspectPlat.cs` 并存，主程序当前调用的是 `VisionInspectPlat`。
- 相机和运动卡都采用抽象类/接口加厂商实现的结构，新增厂商时应先查看 `CameraBase.cs` 和 `IMotionCard.cs`。
- 主辅机通信、机械手通信和离线结果通信都复用了 `D-COW/Device/TcpServer.cs`，修改协议时需注意区分客户端和消息格式。
