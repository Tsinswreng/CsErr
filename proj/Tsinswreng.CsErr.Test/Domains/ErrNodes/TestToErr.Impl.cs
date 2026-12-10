using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrNodes;

// 實現文件：只放 RegisterToErr 與其用例的實現，聲明見 TestToErr.cs。
public partial class TestErrNodeExtn{
	public partial void RegisterToErr(){
		this.AddTestCase(nameof(ToErr_不帶參數時參數列表為空), ToErr_不帶參數時參數列表為空!);
		this.AddTestCase(nameof(ToErr_型別即該錯誤鍵本身), ToErr_型別即該錯誤鍵本身!);
		this.AddTestCase(nameof(ToErr_帶參數時依序保留), ToErr_帶參數時依序保留!);
	}

	public partial async Task<nil> ToErr_不帶參數時參數列表為空(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		var E = K.ToErr();
		T(E.Args is not null, "參數列表不應為空引用");
		T(E.Args!.Count == 0, $"參數數應為 0，實際 {E.Args.Count}");
		return NIL;
	}

	public partial async Task<nil> ToErr_型別即該錯誤鍵本身(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		var E = K.ToErr();
		// 是同一個引用, 不是複製品
		T(ReferenceEquals(E.Type, K), "型別應與錯誤鍵同一個引用");
		return NIL;
	}

	public partial async Task<nil> ToErr_帶參數時依序保留(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["Word", "__NotBelongToLang__"]);
		var E = K.ToErr("ことば", "zh-CN");
		T(E.Args!.Count == 2, $"參數數應為 2，實際 {E.Args.Count}");
		T((str?)E.Args[0] == "ことば", "第 1 個參數應保留原值");
		T((str?)E.Args[1] == "zh-CN", "第 2 個參數應保留原值");
		return NIL;
	}
}
