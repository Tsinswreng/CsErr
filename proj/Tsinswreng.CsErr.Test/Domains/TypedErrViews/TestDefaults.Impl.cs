using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrViews;

// 實現文件：只放 RegisterDefaults 與其用例的實現，聲明見 TestDefaults.cs。
public partial class TestTypedErrView{
	public partial void RegisterDefaults(){
		this.AddTestCase(nameof(TypedErrView_鍵預設為空字串而非空引用), TypedErrView_鍵預設為空字串而非空引用!);
		this.AddTestCase(nameof(TypedErrView_路徑分隔符預設為斜槓), TypedErrView_路徑分隔符預設為斜槓!);
		this.AddTestCase(nameof(TypedErrView_參數預設為空引用), TypedErrView_參數預設為空引用!);
		this.AddTestCase(nameof(TypedErrView_標籤集預設為空集而非空引用), TypedErrView_標籤集預設為空集而非空引用!);
	}

	public partial async Task<nil> TypedErrView_鍵預設為空字串而非空引用(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView();
		T(V.Key == "", $"鍵應為空字串，實際 {V.Key}");
		return NIL;
	}

	public partial async Task<nil> TypedErrView_路徑分隔符預設為斜槓(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView();
		T(V.PathSep == "/", $"分隔符應為斜槓，實際 {V.PathSep}");
		return NIL;
	}

	public partial async Task<nil> TypedErrView_參數預設為空引用(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView();
		T(V.Args is null, "參數應為空引用");
		return NIL;
	}

	public partial async Task<nil> TypedErrView_標籤集預設為空集而非空引用(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView();
		var Tags = V.Tags;
		T(Tags is not null, "標籤集不應為空引用");
		T(Tags!.Count == 0, $"標籤集應為空，實際 {Tags.Count} 個");
		return NIL;
	}
}
