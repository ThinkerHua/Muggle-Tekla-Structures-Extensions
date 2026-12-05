# Muggle TeklaStructures Extensions

Tools and plugins for Tekla Structures. Please use in accordance with the [Open Source License](LICENSE).

用于 Tekla Structures 的工具和插件。请遵守[开源协议](LICENSE)使用。

---

## Contents 目录

>Development Tools
>开发工具

- [CodingHelper](#codinghelper)
- [Common](#common)
- [Common.WPF](#commonwpf)

>Modeling Aids
>建模辅助工具

- [ShowModelObjectCoordinateSystem](#showmodelobjectcoordinatesystem)
- [SelectBooleans](#selectbooleans)
- [ReorderContourPoints](#reordercontourpoints)
- [ShowContourOrder](#showcontourorder)
- [CopyWithDirection](#copywithdirection)
- [3DRotation](#3drotation)
- [MoveToElevation](#movetoelevation)
- [LocateToPrecisePosition](#locatetopreciseposition)
- [ConnectionStatusFilter](#connectionstatusfilter)
- [ExtendBeam](#extendbeam)
- [AlignColumnControlPointsWithCentroid](#aligncolumncontrolpointswithcentroid)
- [ProjectBeamOntoPlane](#projectbeamontoplane)
- [FitEndToPlane](#fitendtoplane)
- [CreateEvenlyDistributedBeams](#createevenlydistributedbeams)

>Components
>组件

- [MG1001](#mg1001)
- [MG1002](#mg1002)
- [HJ1001](#hj1001)
- [WK1001](#wk1001)
- [MJ5001](#mj5001)
- [KJ1001](#kj1001)
- [KJ1002](#kj1002)
- [KJ1003](#kj1003)
- [KJ1004](#kj1004)
- [KJ2001](#kj2001)
- [DC2001](#dc2001)
- [DC4001](#dc4001)

---

## CodingHelper

This tool has been published to [NuGet](https://www.nuget.org/packages/Muggle.TsExtensions.CodingHelper/).

When creating custom components, it is usually necessary to manually write a large amount of code for component parameters (in PluginData class, Plugin class and ViewModel class) and apply attributes, which is tedious and time-consuming.

This analyzer is designed to solve this problem, containing source generators and corresponding diagnostics. It helps quickly generate code for component parameters, avoiding mismatches that may occur from manual coding, saving time, and allowing more focus on the core logic of the component.

Starting from version 2.1.0-beta.1, it also supports generating a simple user interface.

此工具已发布至[NuGet](https://www.nuget.org/packages/Muggle.TsExtensions.CodingHelper/)。

通常在制作自定义组件时，总要手动为组件参数编写大量的代码（在 PluginData 类、Plugin 类和 ViewModel 类中）并添加上相关的特性，很繁重很浪费时间。

此分析器用于解决此问题，包含源生成器和与之配套的诊断器，有助于快速生成组件参数相关的代码，避免手动编写可能的失误导致不匹配，节约时间，有更多的精力关注于组件的核心逻辑。

从 2.1.0-beta.1 版本起，还支持生成简易的用户界面。

Usage [see here](CodingHelper/Readme.md).

用法 [参见这里](CodingHelper/Readme.md)。

## Common

Defines some practical types, methods, and rewrites of some officially implemented methods,

定义了一些实用的类型、方法，以及对一些官方实现的方法进行了重写。

## Common.WPF

Contains some common **assets** (vector graphics), **user controls**, **data templates**, **value converters** and **localization tool**.

包含一些通用的**资产**（矢量图形）、**自定义控件**、**数据模板**、**值转换器**和**本地化工具**。

<div align="center">
  <img src="Resources/Introduction_Gallery.gif" alt="Gallery">
  <p>Gallery</p>
</div>

## ShowModelObjectCoordinateSystem

## 显示模型零件坐标系

The macros "Show coordinate system" from Tekla Structures need to be started with a double click each time and can only be run once. This tool allows you to start it once and run several times. Useful for debugging.

软件自带的宏每次均需双击启动，且只能运行一次。本工具可以一次启动，多次点选并显示零件的坐标系。调试时很有用。

![ShowModelObjectCoordinateSystem](Resources/Introduction_ShowModelObjectCoordinateSystem.gif)

## SelectBooleans

## 选择布尔操作对象

Useful when modeling pipe truss, when there are many Boolean objects overlapped, it is difficult to select Boolean object of a part, this tool can be useful. Even if "Cuts and added material" and "Fittings" display are turned off in the view.

在管桁架建模时很有用，当有很多布尔操作对象重叠在一起时，要选中某一个零件的布尔操作对象很困难，此工具可派上用场，即使视图中关闭了“切割”或“末端对齐”显示也依然能够选中。

![SelectBooleans](Resources/Introduction_SelectBooleans.gif)

## ReorderContourPoints

## 重排多边形板轮廓点顺序

Not sure if this is a bug or not, but sometimes when you creat a contour plate, the actual order of the generated contour points is not the same as creating order.

In cases where the order is very important (for example, when defining sections), this tool can be used to specify the order.

不清楚是不是 BUG，有时候绘制多边形板时，实际生成的轮廓点顺序，并不是绘制时的顺序。

某些情况下顺序很重要时（比如定义截面时），则可以使用此工具指定顺序。

![ReorderContourPoints](Resources/Introduction_ReorderContourPoints.gif)

## ShowContourOrder

## 显示轮廓点顺序

Display the sequence of contour points using numbers.

用编号显示轮廓点顺序。

## CopyWithDirection

## 带基点和方向复制

Suitable for situations that require batch copying with rotation, avoiding the tedious process of copying first and then rotating each one individually.

适用于需要批量复制且带有旋转的情形，避免先复制再一个个旋转角度的繁琐操作。

![CopyWithDirection](Resources/Introduction_CopyWithDirection.gif)

## 3DRotation

## 三维旋转

Offers more options than the rotation commands provided by the system.

比系统提供的旋转命令多一些选项。

![3dRotation](Resources/Introduction_3dRotation.png)

## MoveToElevation

## 移动到指定标高

Easily move model objects to a specified elevation; you can specify the target elevation as top elevation, center elevation, or bottom elevation, and you can also specify whether it is a global elevation or a relative elevation.

You can start the command first and then select the model objects, or you can select the model objects first and then start the command.

便捷地移动模型对象到指定标高，可指定目标标高是顶标高、中心标高或底标高，还可指定是全局标高或相对标高。

可以先启动命令，再选择模型对象；也可先选择模型对象，再启动命令。

![MoveToElevation](Resources/Introduction_MoveToElevation.png)

## LocateToPrecisePosition

## 重定位到精确的位置

During the modeling process, columns and beams sometimes have slight deviations (such as a length of 5999.99, etc.) that can be corrected using this tool. It is especially suitable for frame structures.

You can select the columns and beams first, and then execute the command; or you can execute the command first and then select the columns and beams.

建模过程中，柱梁有时会有一些微小的偏差（如长度为 5999.99 等），可用此工具修复。特别适用于框架结构。

可先选中柱梁，再执行命令；也可先执行命令再选择柱梁。

## ConnectionStatusFilter

## 组件状态过滤

The selection filter provided by the system cannot filter the state of components, this tool can solve that problem.

系统提供的选择过滤无法过滤组件的状态，此工具可解决该问题。

![ConnectionStatusFilter](Resources/Introduction_ConnectionStatusFilter.png)

## ExtendBeam

## 延伸梁

The three extension tools provided by the system are not very convenient. This tool only requires selecting the beams that need to be extended, and they will automatically extend to nearby column (three options: 'middle plane', 'bounding box plane', 'surface') or beam (non-optional: 'middle plane').

You can first select the beams that need to be extended and then execute the command; or you can execute the command first and then select the beams that need to be extended.

系统提供的三款延伸工具不是很方便，此工具仅需选择要进行延伸的梁，即可自动进行延伸到附近的柱（三个选项：“中心平面”、“包围框”、“表面”）或梁（非可选项：“中心平面”）。

可先选中需延伸的梁，再执行命令；也可先执行命令，再选择需延伸的梁。

![ExtendBeam](Resources/Introduction_ExtendBeam.png)

## AlignColumnControlPointsWithCentroid

## 柱控制点对齐到中心

When tracing to create a model, some drawing column leader lines don’t point to the center of the column, and the snap placement is at the corners of the column's bounding box. After placement, you can use this tool to move the column control point to the center without moving the column itself.

描图建模时，某些图纸柱标注引线不是指向柱中心，捕捉放置位置在柱外框角落，放置完成后可以用此工具在不移动柱位置的前提下，将柱控制点移动到中心。

![AlignColumnControlPointsWithCentroid](Resources/Introduction_AlignColumnControlPointsWithCentroid.png)

## ProjectBeamOntoPlane

## 梁投影到平面

Draw beams on the plan, then use this tool to batch project them onto the slope. You can choose the projection direction.

在平面图绘制梁，然后使用此工具批量将其投影到斜面上。可选择投影方向。

![ProjectBeamOntoPlane](Resources/Introduction_ProjectBeamOntoPlane.png)

## FitEndToPlane

## 末端对齐到平面

Select beam and pick a face to fix the end of beam to this face.

选中梁再选择一个表面，使梁末端对齐到此表面。

## CreateEvenlyDistributedBeams

## 创建均布梁

Create evenly distributed beams between two beams.

在两根梁之间均匀布置梁。

## MG1001

### Portal frame structure series connection - vertical connection between portal frame side column and beam

### 门刚系列节点 - 门刚边柱与梁竖向连接

The feature is that it can automatically adjust the column height according to the end plate size. Custom components (within the software, not defined using the API) cannot do this and require manual adjustment of the column height.

特点是可以根据端板尺寸自动调整柱高度。参数化自定义组件（软件内定义，不是使用 API 定义）做不到这一点，需要手动调整柱高。

![MG1001](Resources/Introduction_MG1001.gif)

## MG1002

### Portal frame structure series connection - horizontal connection between portal frame middle column and two beams

### 门刚系列节点 - 门刚中柱与梁横向连接

Suitable for portal frame middle column with uniform or symmetric variable cross-section connect with uniform or tapered beams.

适用于门刚结构等截面或对称变截面中柱，与等截面或楔形梁横向连接。

![MG1002](Resources/Introduction_MG1002.gif)

## HJ1001

### Truss structure series connection - circular tube butt joint

### 桁架系列节点 - 圆管对接

The feature is applicable to curved beams (creat using "CurvedBeam" or "PolyBeam" command). Custom components can only be used for connecting straight beams and are not suitable for curved beams.

特点是对曲线梁，即用 CurvedBeam (曲梁)或 PolyBeam (多边形梁)绘制的梁也适用。参数化组件只能用于直线梁对接，对于曲线梁无法胜任。

![HJ1001](Resources/Introduction_HJ1001.gif)

## WK1001

### Latticed shell structure series connection - square tube member connection

### 网壳系列节点 - 方管杆件连接

The feature can automatically adjust the normal direction of members. (Currently, this function can only be activated from the main interface; starting from the component catalog will not adjust the normal direction.)

It can also automatically determine the diameter of the connecting tube based on the specified minimum clearance.

特点是可以自动调整杆件的法向。（目前只能从主界面启动实现此功能，从组件目录启动不会调整法向）

也可以根据指定的最小净间距自动确定连接筒的直径。

![WK1001](Resources/Introduction_WK1001.gif)

## MJ5001

### Embedded part - embedded part at the end of H-beam

### 埋件 - H型梁端头埋件

Applicable to the connection between the end of H-beam steel and concrete.

适用于H型钢梁端头与混凝土连接。

![MJ5001](Resources/Introduction_MJ5001.gif)

## KJ1001

### Frame structure series connection - connection between box column and H-beam

### 框架系列节点 - 箱型柱与H型钢连接

Flange welding, web bolting.

翼缘焊接，腹板栓接。

![KJ1001](Resources/Introduction_KJ1001.gif)

## KJ1002

### Frame structure series connection - lateral restraint of beam flange

### 框架系列节点 - 钢梁翼缘侧向约束

Applicable to lateral restraint of H-beam steel girders.

适用于H型钢梁侧向约束。

![KJ1002](Resources/Introduction_KJ1002.gif)

## KJ1003

### Frame structure series connection - connection between box column and H-beam

### 框架系列节点 - 箱型柱与H型钢连接

Welded short beam, fully bolted.

焊短梁，全栓接。

## KJ1004

### Frame structure series connection - connection between box column and H-beam

### 框架系列节点 - 箱型柱与H型钢连接

Welded short beam, flange welding, web bolting.

焊短梁，翼缘焊接，腹板栓接。

## KJ1001

### Frame structure series connection - connection between box column and H-beam

### 框架系列节点 - 箱型柱与H型钢连接

Includes three types of connections: 1. Flange welding, web bolting; 2. Welded short beam, fully bolted; 3. Welded short beam, flange welding, web bolting.
**Known issue: Welding preparation cannot be applied to non-orthogonal beams (referring to left-right skew, up-down tilt does not affect), otherwise it will cause the model to disappear**

包含三种连接形式：1. 翼缘焊接，腹板栓接; 2. 焊短梁，全栓接; 3. 焊短梁，翼缘焊接，腹板栓接。
**已知问题：焊接准备不能作用于非正交梁(指左右歪斜，上下倾斜不影响)，否则会造成模型消失**

## KJ2001

### Frame structure series detail - box column with external column base

### 框架系列细部 - 箱型柱外包柱脚

Anchor bolts, exterior studs, internal diaphragm.

柱脚锚栓，外侧栓钉，内部隔板。

![KJ2001](Resources/Introduction_KJ2001.gif)

## DC2001

### Crane beam series detail - crane beam bracket

### 吊车梁系列细部 - 吊车梁牛腿

You can choose single or double brackets, and for double brackets, the left and right can be the same or different.
To adjust the orientation, you can edit the up direction in the general tab.

可选单、双牛腿，双牛腿可选左右相同或不同。要调整朝向可在通用选项卡中编辑向上方向。

![DC2001](Resources/Introduction_DC2001.gif)

## DC4001

### Crane beam series part - crane beam

### 吊车梁系列零件 - 吊车梁

20G520 drawing collection crane beam.

20G520 图集吊车梁。

![DC4001](Resources/Introduction_DC4001.gif)
