using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.WebAnss;

// 實現文件：只放 RegisterDefaults 與其用例的實現，聲明見 TestDefaults.cs。
public partial class TestWebAns{
	public partial void RegisterDefaults(){
		this.AddTestCase(nameof(WebAns_新建時資料與錯誤皆為空引用), WebAns_新建時資料與錯誤皆為空引用!);
	}

	public partial async Task<nil> WebAns_新建時資料與錯誤皆為空引用(obj? O){
		var T = Assert.IsTrue;
		IWebAns<obj> A = new WebAns<obj>();
		T(A.Data is null, "資料應為空引用");
		// 錯誤列表為空引用而不是空集: 序列化時不出現該字段
		T(A.Errors is null, "錯誤列表應為空引用");
		return NIL;
	}
}
