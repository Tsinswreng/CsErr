using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterMk 與其用例的實現，聲明見 TestMk.cs。
public partial class TestTypedErr{
	public partial void RegisterMk(){
		this.AddTestCase(nameof(TypedErrMk_型別與參數皆設好), TypedErrMk_型別與參數皆設好!);
		this.AddTestCase(nameof(TypedErrMk_不帶參數時參數列表為空), TypedErrMk_不帶參數時參數列表為空!);
	}

	public partial async Task<nil> TypedErrMk_型別與參數皆設好(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		var E = TypedErr.Mk(K, "x", 1);
		T(ReferenceEquals(E.Type, K), "型別應與傳入的錯誤鍵同一個引用");
		T(E.Args!.Count == 2, $"參數數應為 2，實際 {E.Args.Count}");
		T((str?)E.Args[0] == "x", "第 1 個參數應為 x");
		T((int?)E.Args[1] == 1, "第 2 個參數應為 1");
		return NIL;
	}

	public partial async Task<nil> TypedErrMk_不帶參數時參數列表為空(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		var E = TypedErr.Mk(K);
		T(E.Args is not null, "參數列表不應為空引用");
		T(E.Args!.Count == 0, $"參數數應為 0，實際 {E.Args.Count}");
		return NIL;
	}
}
