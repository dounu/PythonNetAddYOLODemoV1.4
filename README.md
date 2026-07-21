基于C#+Python+YOLOV26联合编程，V1.4版本，增加TCP&UDP通信功能


更新日志：
V1.0

V1.1

V1.2

V1.3
	1.增加图片轮播功能
	2.增加获取图片文件夹的图片轮播
	3.优化Py.GIL()使用死锁问题
V1.4
	1.增加TCP&UDP通信功能且使用HslCommunicationDemo作为接口实现，增加独立窗口，为方便后续扩展，实现可选择不同通讯方式




资料：
1.使用ultralytics官方平台训练模型， https://platform.ultralytics.com/xun001/datasets/ylr-yolotrain 


NuGet包管理
	1.安装Python.DotNet
	2.安装 HslCommunication




知识点：
1.using (Py.GIL())代码块的作用：
	在 Python.NET中，Py.GIL() 用于确保在当前线程中执行Python代码时，GIL被持有，这样可以安全地调用Python代码而不会破坏Python对象的状态。
	using语句确保在代码块执行完毕后，GIL会被正确释放；
2.PythonEngine初始化后，执行完Python脚本后，需要释放资源。
	但直接调用PythonEngine.Shutdown()，会报错：
		BinaryFormatter serialization and deserialization are disabled within this application。
	这是因为 .NET 5 及更高版本出于安全考虑默认禁用了 BinaryFormatter。
	Python.NET 在执行 PythonEngine.Shutdown() 时依赖于BinaryFormatter。
	所以我们可以使用AppContext设置开关来临时启用BinaryFormatter。
3.调用Python代码中的方法为异步方法，需要做额外处理（Python代码修改为如下异步代码）：
	此时，我们的C#调用代码需要做如下修改：
		 1 await Task.Run(() =>
		 2 {
		 3     try
		 4     {
		 5         using (Py.GIL())
		 6         {
		 7             Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} python脚本准备执行");
		 8             dynamic asyncio = Py.Import("asyncio");  // 导入异步模块
		 9             dynamic pylab = Py.Import(scriptName);   // 导入模块（传入py文件名即可）
		10             dynamic py = asyncio.run(pylab.main());  // 执行该py脚本的异步main函数
		11             Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} 执行python脚本成功，返回值：{py}");
		12             result = (int)py == 0;
		13         }
		14     }
		15     catch (PythonException ex)
		16     {
		17         Console.WriteLine(ex.ToString());
		18     }
		19 });
	我们将Python的异步编程模块："asyncio"导入后，调用 asyncio.run(pylab.main());
	将目标模块的main方法作为参数传入，这样我们才能在python脚本执行之后拿到执行结果，相当于C#同步调用异步方法，等待方法执行完毕（否则会直接返回！！！）。











问题点：
1.报错： PythonEngine.Initialize()初始化失败，报错：“初始化python失败，“Delegates”的类型初值设定项引发异常”
	运行平台需要使用X64，否则PythonEngine.Initialize();Python初始化引擎会报错：“初始化python失败，“Delegates”的类型初值设定项引发异常”
2.异步执行检测可能会没反应，同步执行没问题
3.
	1.// 初始化引擎
		PythonEngine.Initialize();
		PythonEngine.BeginAllowThreads();//增加
	2.
		AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
		PythonEngine.Shutdown();
		AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", false);
	异步正常
	参考代码：
		public async Task<bool> ExecutePythonScript(string scriptName)
13     {
14         bool result = false;
15         Runtime.PythonDLL = _pythonDllPath;
16         PythonEngine.Initialize();
17         dynamic sys = Py.Import("sys");
18         sys.path.append(_workDir);
19         PythonEngine.BeginAllowThreads();
20         await Task.Run(() =>
21         {
22             try
23             {
24                 using (Py.GIL())
25                 {
26                     Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} python脚本准备执行");
27                     dynamic testModule = Py.Import(scriptName);// 导入模块（传入py文件名即可）
28                     dynamic py = testModule.main();// 执行该py脚本的main函数
29                     Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} 执行python脚本成功，返回值：{py}");
30                     result = (int)py == 0;
31                 }
32             }
33             catch (Exception ex)
34             {
35                 Console.WriteLine(ex.ToString());
36             }
37         });
38         // 使用AppContext设置开关来临时启用BinaryFormatter
39         AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
40         PythonEngine.Shutdown();
41         AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", false);
42 
43         return result;
44     }
		如果你想在C#多线程中，使用Python对象（如上图我在Task.Run()中运行），需要调用PythonEngine.BeginAllowThreads()，否则无法达到预期效果；
		PythonEngine初始化后，执行完Python脚本后，需要释放资源。
		但直接调用PythonEngine.Shutdown()，会报错：BinaryFormatter serialization and deserialization are disabled within this application。
		这是因为 .NET 5 及更高版本出于安全考虑默认禁用了 BinaryFormatter。Python.NET 在执行 PythonEngine.Shutdown() 时依赖于BinaryFormatter。
		所以我们可以使用AppContext设置开关来临时启用BinaryFormatter。







开发问题点：
2026.7.3
	1.程序运行，运行Python脚本时频繁出现死锁情况，运行到using (Py.GIL())进程不再往下执行，程序卡死，无法继续运行，必须强制结束进程。



开发更新想法：
2026.7.3
	1.UI层面
		1.1.增加轮播图显示文件夹图片
		1.2.优化现有加载模型、加载图片、运行检测、检测参数设置



开发更新日志：
V1.3  --- 2026.07.10
	1.增加图片轮播功能
	2.增加获取图片文件夹的图片轮播
	3.优化Py.GIL()使用死锁问题