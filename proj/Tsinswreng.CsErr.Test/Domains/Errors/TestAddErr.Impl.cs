using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Errors;

// 實現文件：只放 RegisterAddErr 與其用例的實現，聲明見 TestAddErr.cs。
public partial class TestErrorsExtn{
	public partial void RegisterAddErr(){
		this.AddTestCase(nameof(AddErr_加入後錯誤列表含該項), AddErr_加入後錯誤列表含該項!);
		this.AddTestCase(nameof(AddErr_錯誤列表為空引用時自動建立), AddErr_錯誤列表為空引用時自動建立!);
		this.AddTestCase(nameof(AddErr_返回自身以便鏈式), AddErr_返回自身以便鏈式!);
		this.AddTestCase(nameof(AddErr_對Answer加錯誤只記理由不動Ok), AddErr_對Answer加錯誤只記理由不動Ok!);
	}

	public partial async Task<nil> AddErr_加入後錯誤列表含該項(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		Z.AddErr("數據庫連線失敗");
		T(Z.Errors.Count == 1, $"錯誤數應為 1，實際 {Z.Errors.Count}");
		T((str?)Z.Errors[0] == "數據庫連線失敗", "第一項應為原字串");
		return NIL;
	}

	public partial async Task<nil> AddErr_錯誤列表為空引用時自動建立(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		Z.Errors = null!;
		Z.AddErr("甲");
		var Errs = Z.Errors;
		T(Errs is not null, "錯誤列表應被自動建立");
		T(Errs!.Count == 1, $"錯誤數應為 1，實際 {Errs.Count}");
		return NIL;
	}

	public partial async Task<nil> AddErr_返回自身以便鏈式(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		T(ReferenceEquals(Z.AddErr("甲"), Z), "應返回同一個容器引用");
		return NIL;
	}

	public partial async Task<nil> AddErr_對Answer加錯誤只記理由不動Ok(obj? O){
		var T = Assert.IsTrue;
		// Ok 只由調用方宣告成功: OkWith 或直接賦值。
		// 故先設成功再加錯誤, Ok 應仍為 true。
		IAnswer<int> A = new Answer<int>();
		A.OkWith(7);
		A.AddErr("事後記下的錯誤");
		T(A.Ok, "加錯誤不應清掉 Ok");
		T(A.Errors.Count == 1, $"錯誤數應為 1，實際 {A.Errors.Count}");
		return NIL;
	}
}
