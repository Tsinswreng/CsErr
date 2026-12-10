using Tsinswreng.CsTreeTest;

namespace CsErr.Test;

[Doc($$"""
測試入口：建樹 → 跑 → 退出碼，順序不可調換。

被測的都是純數據與純函數，測試類不需要外部服務，故不裝配容器。

#Eg[
	```sh
	dotnet run --project proj/Tsinswreng.CsErr.Test
	```
]
""")]
internal static class Program{
	[Doc("""
	跑完整棵測試樹；有失敗用例時退出碼為 1。
	""")]
	public static async Task<i32> Main(){
		// 1: 建樹；此時各測試類被實例化，用例掛到樹上。
		var Tree = CsErrTest.MkTree();

		// 2: 執行並打印匯總；默認不因失敗而拋，成敗由下面的退出碼表達。
		var Summary = await new TreeTestExecutor().RunEtPrint(Tree);

		// 3: 沒有失敗用例才算成功。
		return Summary.Failed > 0 ? 1 : 0;
	}
}
