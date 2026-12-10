using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterToString 與其用例的實現，聲明見 TestToString.cs。
public partial class TestTypedErr{
	public partial void RegisterToString(){
		this.AddTestCase(nameof(TypedErr_ToString_內層錯誤之文字出現於輸出), TypedErr_ToString_內層錯誤之文字出現於輸出!);
		this.AddTestCase(nameof(TypedErr_ToString_無內容時亦不拋出), TypedErr_ToString_無內容時亦不拋出!);
	}

	public partial async Task<nil> TypedErr_ToString_內層錯誤之文字出現於輸出(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		E.AddErr("內層錯誤甲");
		var S = E.ToString();
		T(S.Contains("內層錯誤甲"), "輸出應含內層錯誤的文字");
		return NIL;
	}

	public partial async Task<nil> TypedErr_ToString_無內容時亦不拋出(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		var S = E.ToString();
		T(S is not null, "輸出不應為空引用");
		return NIL;
	}
}
