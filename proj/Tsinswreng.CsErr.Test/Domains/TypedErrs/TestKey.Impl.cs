using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterKey 與其用例的實現，聲明見 TestKey.cs。
public partial class TestTypedErr{
	public partial void RegisterKey(){
		this.AddTestCase(nameof(TypedErr_Key_鍵等於型別之全路徑), TypedErr_Key_鍵等於型別之全路徑!);
		this.AddTestCase(nameof(TypedErr_Key_改了型別則鍵跟著變), TypedErr_Key_改了型別則鍵跟著變!);
	}

	public partial async Task<nil> TypedErr_Key_鍵等於型別之全路徑(obj? O){
		var T = Assert.IsTrue;
		var Root = ErrNode.Mk(null, ["User"]);
		var K = ErrNode.Mk(Root, ["InvalidToken"]);
		var E = TypedErr.Mk(K);
		T(E.Key == "User/InvalidToken", $"鍵應為 User/InvalidToken，實際 {E.Key}");
		T(E.Key == K.ToString(), "鍵應與型別的全路徑一致");
		return NIL;
	}

	public partial async Task<nil> TypedErr_Key_改了型別則鍵跟著變(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		T(E.Key == "A", $"鍵應為 A，實際 {E.Key}");
		E.Type = ErrNode.Mk(null, ["B"]);
		// 鍵不是快照, 是由型別現算的
		T(E.Key == "B", $"改型別後鍵應為 B，實際 {E.Key}");
		return NIL;
	}
}
