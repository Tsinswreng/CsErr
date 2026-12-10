using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Errors;

// 實現文件：只放 RegisterToTypedErr 與其用例的實現，聲明見 TestToTypedErr.cs。
public partial class TestErrorsExtn{
	public partial void RegisterToTypedErr(){
		this.AddTestCase(nameof(ToTypedErr_錯誤列表為空時拋出), ToTypedErr_錯誤列表為空時拋出!);
		this.AddTestCase(nameof(ToTypedErr_首項不可適配時拋出), ToTypedErr_首項不可適配時拋出!);
		this.AddTestCase(nameof(ToTypedErr_首項為錯誤鍵時型別全路徑對得上), ToTypedErr_首項為錯誤鍵時型別全路徑對得上!);
		this.AddTestCase(nameof(ToTypedErr_其餘項原樣進返值之錯誤列表), ToTypedErr_其餘項原樣進返值之錯誤列表!);
	}

	public partial async Task<nil> ToTypedErr_錯誤列表為空時拋出(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		var Threw = false;
		try{
			Z.ToTypedErr();
		}catch(Exception){
			Threw = true;
		}
		T(Threw, "錯誤列表為空時應拋出");
		return NIL;
	}

	public partial async Task<nil> ToTypedErr_首項不可適配時拋出(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		Z.Errors.Add("只是一條人話, 沒有錯誤鍵");
		var Threw = false;
		try{
			Z.ToTypedErr();
		}catch(Exception){
			Threw = true;
		}
		T(Threw, "首項不可適配時應拋出");
		return NIL;
	}

	public partial async Task<nil> ToTypedErr_首項為錯誤鍵時型別全路徑對得上(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		var Root = ErrNode.Mk(null, ["User"]);
		Z.Errors.Add(ErrNode.Mk(Root, ["PasswordNotMatch"]));
		var E = Z.ToTypedErr();
		T(E.Type.ToString() == "User/PasswordNotMatch", $"型別全路徑應為 User/PasswordNotMatch，實際 {E.Type}");
		return NIL;
	}

	public partial async Task<nil> ToTypedErr_其餘項原樣進返值之錯誤列表(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		Z.Errors.Add(ErrNode.Mk(null, ["A"]));
		Z.Errors.Add("第二項");
		Z.Errors.Add("第三項");
		var E = Z.ToTypedErr();
		// 餘者不轉換、不攤平, 原樣留著
		T(E.Errors.Count == 2, $"錯誤數應為 2，實際 {E.Errors.Count}");
		T((str?)E.Errors[0] == "第二項", "第 1 項應原樣保留");
		T((str?)E.Errors[1] == "第三項", "第 2 項應原樣保留");
		return NIL;
	}
}
