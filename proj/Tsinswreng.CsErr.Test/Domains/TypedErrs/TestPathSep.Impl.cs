using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterPathSep 與其用例的實現，聲明見 TestPathSep.cs。
public partial class TestTypedErr{
	public partial void RegisterPathSep(){
		this.AddTestCase(nameof(TypedErr_PathSep_分隔符取自型別), TypedErr_PathSep_分隔符取自型別!);
		this.AddTestCase(nameof(TypedErr_PathSep_型別的自訂分隔符會被帶出), TypedErr_PathSep_型別的自訂分隔符會被帶出!);
	}

	public partial async Task<nil> TypedErr_PathSep_分隔符取自型別(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		var E = TypedErr.Mk(K);
		T(E.PathSep == K.PathSep, "分隔符應取自型別");
		T(E.PathSep == "/", $"分隔符應為斜槓，實際 {E.PathSep}");
		return NIL;
	}

	public partial async Task<nil> TypedErr_PathSep_型別的自訂分隔符會被帶出(obj? O){
		var T = Assert.IsTrue;
		// 路徑相關成員是 init-only, 只能在建立時指定
		var K = new ErrNode{
			RelaPathSegs = ["A", "B"]
			,PathSep = "."
		};
		var E = TypedErr.Mk(K);
		T(E.PathSep == ".", $"分隔符應為 .，實際 {E.PathSep}");
		T(E.Key == "A.B", $"鍵應為 A.B，實際 {E.Key}");
		return NIL;
	}
}
