using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

namespace Tsinswreng.CsErr.Scripts;

/// 以 win-x64 NativeAOT 發布 `Tsinswreng.CsErr.Test`，再運行發布物，
/// 驗證剪裁與 AOT 之後測試仍全部通過。
///
/// `PublishAot` 寫在測試工程本身（`Tsinswreng.CsErr.Test.csproj`），不寫進 `Directory.Build.props`：
/// 被引用的 CsCore 多目標 `netstandard2.0`，而 netstandard2.0 不支援 AOT；
/// 從命令列傳 `-p:PublishAot=true` 是全域屬性、會連帶打到 CsCore，故不能那樣傳。
internal static partial class TestWinAot{

	/// 執行：publish -c Release -r win-x64 → 運行 publish 目錄下的測試 exe。
	internal static async Task Main(ISCtx Ctx, CT Ct){
		var TestProject = Ctx.RootDir/"proj/Tsinswreng.CsErr.Test/Tsinswreng.CsErr.Test.csproj";

		// step 1: 以 Release 配置發布 win-x64 NativeAOT 測試 executable。
		// 發布失敗（缺 ILCompiler 套件、缺 MSVC 連結器）時 Exe 直接拋，訊息會帶在命令輸出裏。
		await Exe(
			"dotnet"
			,["publish", TestProject, "-c", "Release", "-r", "win-x64"]
			,Ct
		);

		// step 2: 運行發布出來的原生測試程式；用例失敗時退出碼非零，Exe 拋出後由 dispatcher 轉成進程退出碼。
		// 輸出路徑固定為 bin/Release/{Tfm}/{Rid}/publish。
		var PublishExe = Ctx.RootDir/"proj/Tsinswreng.CsErr.Test/bin/Release"/Ctx.Tfm/"win-x64/publish/Tsinswreng.CsErr.Test.exe";
		await Exe(PublishExe, [], Ct);
	}
}
