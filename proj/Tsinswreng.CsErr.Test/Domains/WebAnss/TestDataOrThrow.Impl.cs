using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.WebAnss;

// 實現文件：只放 RegisterDataOrThrow 與其用例的實現，聲明見 TestDataOrThrow.cs。
public partial class TestWebAnsExtn{
	public partial void RegisterDataOrThrow(){
		this.AddTestCase(nameof(WebAnsDataOrThrow_無錯誤時返資料), WebAnsDataOrThrow_無錯誤時返資料!);
		this.AddTestCase(nameof(WebAnsDataOrThrow_錯誤列表為空集時返資料), WebAnsDataOrThrow_錯誤列表為空集時返資料!);
	}

	public partial async Task<nil> WebAnsDataOrThrow_無錯誤時返資料(obj? O){
		var T = Assert.IsTrue;
		IWebAns<obj> A = WebAns.Mk("資料");
		T((str?)A.DataOrThrow() == "資料", "無錯誤時應返資料");
		return NIL;
	}

	public partial async Task<nil> WebAnsDataOrThrow_錯誤列表為空集時返資料(obj? O){
		var T = Assert.IsTrue;
		IWebAns<obj> A = WebAns.Mk("資料", []);
		T((str?)A.DataOrThrow() == "資料", "錯誤列表為空集時應返資料");
		return NIL;
	}
}
