using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterAddDebugInfo 與其用例的實現，聲明見 TestAddDebugInfo.cs。
public partial class TestITypedErrExtn{
	public partial void RegisterAddDebugInfo(){
		this.AddTestCase(nameof(AddDebugInfo_追加而非覆蓋), AddDebugInfo_追加而非覆蓋!);
		this.AddTestCase(nameof(AddDebugInfo_調試資訊為空引用時自動建立), AddDebugInfo_調試資訊為空引用時自動建立!);
		this.AddTestCase(nameof(AddDebugInfo_返回自身以便鏈式), AddDebugInfo_返回自身以便鏈式!);
	}

	public partial async Task<nil> AddDebugInfo_追加而非覆蓋(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		E.AddDebugInfo("甲");
		E.AddDebugInfo("乙", 3);
		T(E.DebugInfo!.Count == 3, $"條數應為 3，實際 {E.DebugInfo.Count}");
		T((str?)E.DebugInfo[0] == "甲", "第 1 條應為甲");
		T((str?)E.DebugInfo[1] == "乙", "第 2 條應為乙");
		return NIL;
	}

	public partial async Task<nil> AddDebugInfo_調試資訊為空引用時自動建立(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		E.DebugInfo = null;
		E.AddDebugInfo("甲");
		T(E.DebugInfo is not null, "調試資訊列表應被自動建立");
		T(E.DebugInfo!.Count == 1, $"條數應為 1，實際 {E.DebugInfo.Count}");
		return NIL;
	}

	public partial async Task<nil> AddDebugInfo_返回自身以便鏈式(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		T(ReferenceEquals(E.AddDebugInfo("甲"), E), "應返回同一個錯誤引用");
		return NIL;
	}
}
