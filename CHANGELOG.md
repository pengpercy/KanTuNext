# Changelog

## 0.1.20

### 中文

- 修复检查更新窗口在检查、已是最新版本、下载、解压和安装确认之间切换时的拉伸变形，保持固定尺寸；镜像编辑和新版本提示按需调整窗口。

### English

- Keep the update dialog size stable between checking, up-to-date, downloading, extracting and ready-to-install states. Resize only for release details and mirror editing.

## 0.1.19

### 中文

- 统一设置和检查更新界面中镜像地址输入框的样式，去除底部强调色横线，使用与应用主题一致的圆角边框及完整的聚焦反馈。
- 统一更新窗口的版本说明与下载进度布局，解压期间禁用取消，完成后确认安装并重启。

### English

- Match the mirror address input in Settings and the update interface to the application theme, with rounded borders and a full focus outline instead of the Fluent bottom accent line.
- Align the release-notes and progress layouts, disable cancellation during extraction, and explicitly confirm installation and restart.

## 0.1.18

### 中文

- 设置和检查更新界面新增下载源及自定义 HTTPS 镜像配置，留空恢复自动选择。
- 国内自动镜像顺序调整为 githubproxy.cc、gh-proxy.com、ghfast.top，再回退 GitHub。自定义镜像优先使用，失败直接回退 GitHub，继续执行官方 SHA-256 校验。

### English

- Add a persistent custom HTTPS mirror option in Settings and the update interface. Save a blank address to restore automatic selection.
- Try githubproxy.cc, gh-proxy.com, ghfast.top and GitHub in that order on mainland China. A custom mirror takes priority worldwide and falls back directly to GitHub. Official SHA-256 verification remains required for mirrored downloads.

## 0.1.17

### 中文
- 应用更新下载优化：仅对带官方 SHA-256 摘要的本仓库 GitHub Release 安装包，在下载前通过 `https://ipinfo.io/country`（2 秒超时，不保存 IP）检测出口地区；仅中国大陆（`CN`）依次尝试 `https://githubproxy.cc/`、`https://ghfast.top/` 与官方源，其他地区、检测失败或无有效摘要时直连官方。遇到超时、网络错误、长度或 SHA-256 不匹配自动回退，取消操作立即停止，校验通过后再替换安装并清理临时文件。

### English
- Update download optimization: for this repository's public GitHub Release packages with a valid official SHA-256 digest, probe egress country via `https://ipinfo.io/country` (2s timeout, no IP stored). Only mainland China (`CN`) tries `https://githubproxy.cc/`, `https://ghfast.top/`, and then the official URL; all other regions, failed probes, or missing digests go straight to GitHub. Automatically falls back on timeout, network error, length mismatch, or SHA-256 mismatch, stops immediately on cancellation, cleans up temporary files, and only hands verified downloads to the updater.

## 0.1.16

### 中文
- Windows 主窗口侧边栏使用 Mica 云母材质，不支持时自动使用主题实色背景。
- Windows 右上角的窗口按钮恢复为 46 × 30，贴齐窗口上边缘。
- 设置窗口改为「通用」和「更新」两组，缩短窗口高度，内容超出时可滚动查看。
- 切换自动检查更新后，自动下载选项的可用状态立即同步。

### English
- The Windows sidebar now uses Mica, with a solid theme background when Mica is unavailable.
- Windows caption buttons return to 46 × 30 and align with the top edge.
- Settings now groups options under General and Updates in a shorter window that scrolls when needed.
- The automatic download switch now responds immediately to changes in automatic update checks.

## 0.1.15

**界面**
- Linux 自绘标题栏模式下，设置窗口同步改为自绘标题栏，复用 6px 圆角、窗口阴影、1px 描边与圆形关闭按钮。

## 0.1.14

**界面与构建**
- Linux 自绘标题栏窗口圆角调整为 6px，并补上窗口阴影（非激活态柔化；无合成器、最大化、全屏时自动回退）。
- 升级运行时与 CI 工具链至 .NET 11。
- 修复 Linux AppImage 打包时的文件权限警告。

## 0.1.13

**界面**
- Linux 自绘标题栏适配圆形窗口按钮（自动识别桌面环境的左/右按钮布局），在开启合成器的桌面上启用 10px 窗口圆角与 1px 描边。
- Linux 下引入内置 `Inter` 字体并优先回退至 `Noto Sans CJK SC` 等现代中文字体，改善中文显示效果并修复部分环境下的 `DemiBold` 字重崩溃问题。

## 0.1.9

**看图**
- 触摸板两指左右滑动切换上一张 / 下一张，和手机相册一样，一次滑动切一张；两指上下滑动仍然缩放，放大后左右滑动改为平移图片。

## 0.1.8

**主窗口**
- 不再扫描代码和依赖目录（node_modules、bin、obj、build、dist、Pods、DerivedData、vendor、Android 的 drawable 等）和 .xcassets、.iconset 等资源包，项目和应用里的小图标不会再混进照片里。
- 设置新增「隐藏小图片」（默认开启）：长和宽都小于 128 像素的图片不显示。
- 不再把 .ico 图标文件当作图片列出。
- 简介面板新增「拍摄地点」，带位置信息的照片可以点「在地图中查看拍摄位置」。

**看图**
- 「在地图中查看拍摄位置」改为用系统自带的地图打开（macOS 的地图、Windows 的地图），没有自带地图时在浏览器中打开 OpenStreetMap。

**界面**
- Windows 上右键菜单和轮播间隔菜单不再那么透，圆角改为 8px。

## 0.1.7

**看图**
- 自动轮播：按 P 或点工具栏播放按钮开始和暂停，按钮外圈显示当前这张的剩余时间；间隔可选 1–15 秒，按 `[` / `]` 减慢或加快。
- 预览条：按 B 显示前后几张照片的缩略图，可放在左侧或底部（Shift+B 切换），点击缩略图直接跳过去，滚轮可以往前后多看几张；在左侧时换图改为上下滑动。
- macOS 菜单栏「显示」新增自动轮播、轮播间隔、加快 / 减慢轮播、预览条的菜单项。
- 识别文字面板打开和关闭时从右侧滑入滑出；「复制全部」改为复制图标，复制后变成绿色对钩，识别出的文字周围亮起一圈绿色光晕。
- 图片信息面板的复制按钮复制后也会显示绿色对钩。
- 顶部的文件名和张数对齐在同一水平线上。

**主窗口**
- 侧边栏空白处可以拖动窗口。
- macOS 侧边栏的毛玻璃改为和访达侧边栏一致的效果；Windows 侧边栏调暗，顶部标题栏区域不再是不透明的。

**界面**
- 右键菜单和轮播间隔菜单改为毛玻璃半透明效果（macOS、Windows 11），圆角更小。
- 设置窗口改为分组卡片样式，开关改为切换按钮。
- 抓手工具的光标恢复为原来的大小（Windows 高分辨率屏幕上不再过小）。

## 0.1.6

**主窗口**
- 侧边栏改为半透明毛玻璃效果，能透出窗口后面模糊的内容（macOS、Windows）。
- 缩略图右键菜单与看图窗口一致：带图标和快捷键，新增打开、显示简介、复制图片、复制文件路径、用默认应用打开，当前标记前打勾。

**看图**
- 工具栏新增全屏按钮，按 F 或 F11 进入或退出全屏，全屏时按 Esc 先退出全屏；macOS 菜单栏「显示」里也有「进入全屏幕」（⌃⌘F）。
- 图片信息面板里字段名与值对齐在同一行。

**界面**
- 面板、菜单、弹出框和看图工具栏使用统一的圆角规格。

## 0.1.5

**主窗口**
- macOS 上侧边栏切换按钮移到分割线左侧；收起侧边栏时它跟着分割线移动，停在窗口按钮旁边，不再先跑到窗口最左边再跳回来。拖动分割线时也跟着走。
- 「简介」弹出面板改为与看图窗口信息面板一致的半透明样式，字段名和值对齐在同一行。

**Windows 和 Linux**
- 左上角不再出现一份重复的窗口标题，菜单按钮不会再与它重叠。
- 右上角的最小化、最大化、关闭按钮紧贴窗口右上角，高度与标题栏一致。

## 0.1.4

**看图**
- 抓手工具：按 H 或点工具栏按钮开启，拖动只移动照片、不会选中文字；按下鼠标时抓手握紧，松开时张开。
- 图片信息面板在任意空白处都能拖动。
- 双击缩略图打开看图窗口时直接出现在最前面，不再先藏在主窗口后面。

**主窗口**
- 收起和展开侧边栏有滑动动画。
- Windows 和 Linux 上，窗口按钮在右上角时，侧边栏切换改为左上角的菜单按钮；Linux 窗口按钮在左边时与 macOS 相同。

**Linux**
- 设置里新增「使用自绘标题栏」开关（默认开启，重启后生效）。
- 自动识别图中文字在 Linux 上默认关闭，可在设置里打开；「识别文字」按钮照常可用。

## 0.1.3

**图中文字直接复制**
- 看图时自动识别照片里的文字，鼠标移到文字上就能直接拖动选中、右键或 ⌘C 复制，不用先点「识别文字」（可在设置里关闭）。
- 只选中一行中的一部分时，复制前会把选中的部分重新识别一遍，复制到的内容和选中的一致。
- 「识别文字」照旧可以标出所有文字、在侧栏列出全文；侧栏加了关闭按钮。

**图片信息**
- 看图时按 I 或点工具栏按钮，在照片上显示半透明的信息面板：相机与镜头、光圈、快门、ISO、焦距、曝光补偿、测光、闪光灯、白平衡等拍摄参数，尺寸、像素数、宽高比、颜色配置、拍摄时间（含时区），以及拍摄地点（可在地图中查看）。
- 面板可以拖动，可以一键复制全部信息。PNG、WebP 里的拍摄信息也能读出来。

**看图**
- 新的右键菜单：图片信息、复制图片、复制文件路径、在访达中显示、用默认应用打开、缩放、旋转、识别文字、标记、移到废纸篓。
- 切换照片改为滑入滑出的过渡，大图不再在切换中途卡住、出现两张图半透明叠在一起的画面。
- 底部工具栏更精致：图标线条更细，上一张 / 下一张按钮和其他按钮大小一致，去掉鼠标悬停高亮，提示气泡稍后才出现。

**主窗口**
- 侧边栏可以拖动调整宽度，也可以用工具栏按钮或 ⌃⌘S（Windows / Linux 为 Ctrl+B）收起；默认宽度改窄，和访达相近。
- 侧边栏有半透明毛玻璃效果（macOS、Windows）。
- 更新提示窗口的按钮不再过窄。

## 0.1.2

- 主窗口记住上次的大小和最大化状态，每次在屏幕中央打开。
- 自动更新：启动后检查 GitHub 上的新版本（可在设置里关闭），下载校验后重新启动即完成更新；也可以选择以后自动下载。Linux 的 deb/rpm 安装会改为打开下载页。
- 看图切换上一张 / 下一张时有简短的过渡：旧图淡出并顺着方向轻移，新图淡入（约 0.2 秒）。删除后跳到下一张也会重新适应窗口。
- 启动更快：窗口出现时间从约 600 ms 缩短到约 410 ms（macOS 实测）。文件夹监视改到后台建立，预先指定中文字体免去回退查找，不再加载 ICU（Linux 安装包也因此不依赖 libicu）。
- 只运行一个看图：再次打开时把已打开的窗口切到前面。
- macOS 菜单栏：看图（关于、检查更新、设置、隐藏、退出）、文件、显示（缩略图大小 ⌘1–⌘4、找图 ⌘F、简介 ⌘I）、照片、窗口、帮助；看图窗口有自己的显示 / 照片菜单。

## 0.1.1

- Linux 支持 TIFF：安装包自带 libtiff（内含 libjpeg-turbo），支持 LZW、Deflate、PackBits、JPEG、传真等常见压缩，以及调色板、灰度、16 位和带透明的图片；多页 TIFF 显示第一页。

## 0.1.0

首个版本：离线看图与图片整理，不联网，不收集任何数据。

**浏览与整理**
- 按月份分组的缩略图时间线，有小 / 中 / 大 / 最大四档尺寸，可以用键盘选图。
- 常用文件夹，可展开子文件夹；文件夹内容变化后自动刷新。
- 筛选：图片、视频、大图片、屏幕快照；「重复照片」可以一键找出内容完全相同的文件。
- 标签：好 / 中 / 差。「最近删除」可以把移到废纸篓的图片恢复到原位置。
- 找图：按文件名或日期（如 2016、2016年6月、6月）筛选。

**看图**
- 适应窗口、实际大小、缩放、旋转，支持播放 GIF / WebP 动图。先按屏幕尺寸解码，放大后才载入原图，所以占用内存少。
- 实况照片（HEIC/JPG + MOV）：在缩略图上有标记；macOS 上可以在窗口内播放动态部分。
- 识别文字（OCR），完全离线：macOS 用系统 Vision，Windows 用系统 OCR，Linux 安装包自带 tesseract（中文 + 英文）。
- 简介：名称、类型、尺寸、大小、拍摄时间、位置。

**格式**
- JPEG、PNG、GIF、WebP、BMP、ICO、HEIC/HEIF、AVIF；macOS 和 Windows 还支持 TIFF，macOS 上另外支持 JPEG XL、PSD 和相机 RAW。
- Windows 和 Linux 安装包自带 libheif（内含 libde265、dav1d），不用另装系统解码扩展就能打开 HEIC/AVIF。
- 视频缩略图（macOS、Windows）。

**平台**
- Windows 10/11 x64、arm64，另有 Windows 7 x64 版本；macOS 12 及以上（Intel / Apple Silicon）；Linux x64 / arm64（AppImage、deb、rpm，需要 glibc 2.31 及以上）。
- macOS 版没有经过公证。第一次打开时，请在 Finder 里右键点 KanTuNext.app →「打开」，或者执行 `xattr -dr com.apple.quarantine /Applications/KanTuNext.app`。
