using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.WebAnss;

// 實現文件：只放 RegisterMk 與其用例的實現，聲明見 TestMk.cs。
public partial class TestWebAns{
	public partial void RegisterMk(){
		this.AddTestCase(nameof(WebAnsMk_設定資料), WebAnsMk_設定資料!);
		this.AddTestCase(nameof(WebAnsMk_設定錯誤列表), WebAnsMk_設定錯誤列表!);
	}

	public partial async Task<nil> WebAnsMk_設定資料(obj? O){
		var T = Assert.IsTrue;
		var A = WebAns.Mk("資料");
		T((str?)A.Data == "資料", $"資料應為「資料」，實際 {A.Data}");
		T(A.Errors is null, "設定資料時錯誤列表應為空引用");
		return NIL;
	}

	public partial async Task<nil> WebAnsMk_設定錯誤列表(obj? O){
		var T = Assert.IsTrue;
		var Errs = new List<ITypedErrView>{
			new TypedErrView{Key = "A"}
			,new TypedErrView{Key = "B"}
		};
		var A = WebAns.Mk(null, Errs);
		T(A.Data is null, "設定錯誤時資料應為空引用");
		T(A.Errors is not null, "錯誤列表不應為空引用");
		T(A.Errors!.Count == 2, $"錯誤數應為 2，實際 {A.Errors.Count}");
		T(A.Errors[0].Key == "A", $"首項鍵應為 A，實際 {A.Errors[0].Key}");
		return NIL;
	}
}
