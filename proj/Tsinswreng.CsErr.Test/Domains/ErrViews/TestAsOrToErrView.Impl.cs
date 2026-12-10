using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrViews;

// 實現文件：只放 RegisterAsOrToErrView 與其用例的實現，聲明見 TestAsOrToErrView.cs。
public partial class TestErrView{
	public partial void RegisterAsOrToErrView(){
		this.AddTestCase(nameof(AsOrToErrView_本來就是視圖的原樣返回), AsOrToErrView_本來就是視圖的原樣返回!);
		this.AddTestCase(nameof(AsOrToErrView_錯誤鍵之全路徑成為視圖之鍵), AsOrToErrView_錯誤鍵之全路徑成為視圖之鍵!);
		this.AddTestCase(nameof(AsOrToErrView_錯誤鍵之標籤被複製), AsOrToErrView_錯誤鍵之標籤被複製!);
		this.AddTestCase(nameof(AsOrToErrView_錯誤鍵無標籤時視圖之標籤為空集), AsOrToErrView_錯誤鍵無標籤時視圖之標籤為空集!);
		this.AddTestCase(nameof(AsOrToErrView_字串不可適配), AsOrToErrView_字串不可適配!);
		this.AddTestCase(nameof(AsOrToErrView_裸異常不可適配), AsOrToErrView_裸異常不可適配!);
		this.AddTestCase(nameof(AsOrToErrView_空值不可適配), AsOrToErrView_空值不可適配!);
	}

	public partial async Task<nil> AsOrToErrView_本來就是視圖的原樣返回(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{Key = "A/B"};
		// 同一個引用, 不再造一個
		T(ReferenceEquals(ErrView.AsOrToErrView(V), V), "應原樣返回同一個引用");
		return NIL;
	}

	public partial async Task<nil> AsOrToErrView_錯誤鍵之全路徑成為視圖之鍵(obj? O){
		var T = Assert.IsTrue;
		var Root = ErrNode.Mk(null, ["User"]);
		var K = ErrNode.Mk(Root, ["PasswordNotMatch"]);
		var V = ErrView.AsOrToErrView(K);
		T(V is not null, "錯誤鍵應可適配成視圖");
		T(V!.Key == "User/PasswordNotMatch", $"鍵應為 User/PasswordNotMatch，實際 {V.Key}");
		return NIL;
	}

	public partial async Task<nil> AsOrToErrView_錯誤鍵之標籤被複製(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"], ["Public"]);
		var V = ErrView.AsOrToErrView(K)!;
		T(V.Tags!.Contains("Public"), "視圖應含 Public 標籤");
		// 改視圖不應連帶改到那些靜態錯誤鍵
		V.Tags.Add("OnlyInView");
		T(!K.Tags!.Contains("OnlyInView"), "改視圖不應污染錯誤鍵的標籤集");
		return NIL;
	}

	public partial async Task<nil> AsOrToErrView_錯誤鍵無標籤時視圖之標籤為空集(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		K.Tags = null;
		var V = ErrView.AsOrToErrView(K)!;
		var Tags = V.Tags;
		T(Tags is not null, "標籤集不應為空引用");
		T(Tags!.Count == 0, $"標籤集應為空，實際 {Tags.Count} 個");
		return NIL;
	}

	public partial async Task<nil> AsOrToErrView_字串不可適配(obj? O){
		var T = Assert.IsTrue;
		T(ErrView.AsOrToErrView("數據庫連線失敗") is null, "裸字串不應可適配成視圖");
		return NIL;
	}

	public partial async Task<nil> AsOrToErrView_裸異常不可適配(obj? O){
		var T = Assert.IsTrue;
		T(ErrView.AsOrToErrView(new Exception("爆了")) is null, "裸異常不應可適配成視圖");
		return NIL;
	}

	public partial async Task<nil> AsOrToErrView_空值不可適配(obj? O){
		var T = Assert.IsTrue;
		T(ErrView.AsOrToErrView(null) is null, "空值不應可適配成視圖");
		return NIL;
	}
}
