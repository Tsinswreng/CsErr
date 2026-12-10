namespace Tsinswreng.CsErr.Scripts;

using System.Runtime.CompilerServices;
using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 子命令共用的執行上下文。
/// dispatcher 統一建立並填入庫的固定事實，子命令直接取用，不各自解析路徑。
public interface ISCtx{
	/// CsErr 庫根目錄（`TswgLib/CsErr`），各命令以此定位 `proj/` 下專案。
	public Pth RootDir{get;set;}
	/// 目標框架（TFM），與 `proj/Directory.Build.props` 的 `TargetFramework` 同步；
	/// 決定發布輸出路徑裏的目錄名（如 `net10.0`），升級 TFM 時此處需同步更新。
	public str Tfm{get;set;}
}

public class SCtx:ISCtx{
	public Pth RootDir{get;set;}
	/// 默認空串，dispatcher 建立時必定覆蓋，故不允許為 null。
	public str Tfm{get;set;} = "";
}

/// CsErr 庫維護腳本的命令列入口。
/// 第一個引數選擇具體腳本；腳本本身負責完整的一次性流程。
///
/// 本專案下的命令一律「一命令一檔」，不拆分 `Xxx.cs` 與 `Xxx.Impl.cs`：
/// 這些是開發期維護腳本，不是業務程式碼，拆檔只增加來回跳檔的成本。
internal static partial class Program{
	/// 將命令列入口分派至具名腳本。
	internal static async Task Main(str[] Args){
		var Ct = default(CT);
		// Program.cs 位於 <庫根>/proj/Tsinswreng.CsErr.Scripts；上推兩級得到庫根。
		var Root = FullPath(DirName(OwnPath())/"../..");

		// step 1: 建立統一的子命令上下文，所有子命令都從中取得 RootDir、Tfm。
		ISCtx Ctx = new SCtx {
			RootDir = Root,
			// 與 proj/Directory.Build.props 的 TargetFramework 同步；升級 TFM 時兩處一起改。
			Tfm = "net10.0",
		};

		if(Args.Length == 0){
			PrintUsage();
			return;
		}

		// step 2: 依首個引數分派；新命令在此與 PrintUsage 各加一行。
		try{
			await Dispatch(Ctx, Ct, Args[0]);
		}catch(Exception Ex){
			// 腳本的失敗多數是「哪一步的退出碼非零」這類已知情況，
			// 子命令自己已把訊息寫清楚，故只印訊息，不佔畫面印堆疊。
			Console.Error.WriteLine(Ex.Message);
			Environment.ExitCode = 1;
		}
	}

	/// 依命令名分派；與 Main 分開，讓 Main 只負責建立上下文與錯誤顯示。
	private static async Task Dispatch(ISCtx Ctx, CT Ct, str Name){
		switch(Name){
			case nameof(TestWinAot):
				await TestWinAot.Main(Ctx, Ct);
				break;
			default:
				throw new ArgumentException($"Unknown Tsinswreng.CsErr script: {Name}.", nameof(Name));
		}
	}

	/// 列出可由 `dotnet run --project proj/Tsinswreng.CsErr.Scripts -- <命令>` 呼叫的腳本。
	private static void PrintUsage(){
		Console.WriteLine("用法: dotnet run --project proj/Tsinswreng.CsErr.Scripts -- <命令>");
		Console.WriteLine($"  {nameof(TestWinAot)}  win-x64 NativeAOT 發布測試工程並運行發布物");
	}

	/// 讓編譯器提供腳本源文件路徑，故腳本不依賴啟動時的當前目錄。
	private static str OwnPath([CallerFilePath] str CallerPath = ""){
		return CallerPath;
	}
}
