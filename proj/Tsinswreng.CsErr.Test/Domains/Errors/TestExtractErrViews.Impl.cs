using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Errors;

// 實現文件：只放 RegisterExtractErrViews 與其用例的實現，聲明見 TestExtractErrViews.cs。
public partial class TestErrorsExtn{
	public partial void RegisterExtractErrViews(){
		this.AddTestCase(nameof(ExtractErrViews_空容器返回空列表), ExtractErrViews_空容器返回空列表!);
		this.AddTestCase(nameof(ExtractErrViews_視圖按原序返回), ExtractErrViews_視圖按原序返回!);
		this.AddTestCase(nameof(ExtractErrViews_嵌套容器被攤平), ExtractErrViews_嵌套容器被攤平!);
		this.AddTestCase(nameof(ExtractErrViews_起點容器自己不入列表), ExtractErrViews_起點容器自己不入列表!);
		this.AddTestCase(nameof(ExtractErrViews_容器自身是視圖時自己也入列表), ExtractErrViews_容器自身是視圖時自己也入列表!);
		this.AddTestCase(nameof(ExtractErrViews_錯誤鍵亦被收為視圖), ExtractErrViews_錯誤鍵亦被收為視圖!);
		this.AddTestCase(nameof(ExtractErrViews_不可適配之項被忽略), ExtractErrViews_不可適配之項被忽略!);
		this.AddTestCase(nameof(ExtractErrViews_自引用不成環), ExtractErrViews_自引用不成環!);
		this.AddTestCase(nameof(ExtractErrViews_兩容器互指不成環), ExtractErrViews_兩容器互指不成環!);
		this.AddTestCase(nameof(ExtractErrViews_同一容器出現於兩分支時各展開一次), ExtractErrViews_同一容器出現於兩分支時各展開一次!);
	}

	public partial async Task<nil> ExtractErrViews_空容器返回空列表(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		T(Z.ExtractErrViews().Count == 0, "空容器應返回空列表");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_視圖按原序返回(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		Z.Errors.Add(new TypedErrView{Key = "A"});
		Z.Errors.Add(new TypedErrView{Key = "B"});
		var Views = Z.ExtractErrViews();
		T(Views.Count == 2, $"視圖數應為 2，實際 {Views.Count}");
		T(Views[0].Key == "A", $"首項應為 A，實際 {Views[0].Key}");
		T(Views[1].Key == "B", $"次項應為 B，實際 {Views[1].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_嵌套容器被攤平(obj? O){
		var T = Assert.IsTrue;
		var Root = new StubErrContainer();
		var Inner = new StubErrContainer();
		Inner.Errors.Add(new TypedErrView{Key = "Inner/Err"});
		Root.Errors.Add(Inner);
		var Views = Root.ExtractErrViews();
		T(Views.Count == 1, $"視圖數應為 1，實際 {Views.Count}");
		T(Views[0].Key == "Inner/Err", $"鍵應為 Inner/Err，實際 {Views[0].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_起點容器自己不入列表(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["Self"]));
		E.AddErr(new TypedErrView{Key = "Child/Err"});
		var Views = E.ExtractErrViews();
		// 只收容器*內容*, 起點自己不會被收
		T(Views.Count == 1, $"視圖數應為 1，實際 {Views.Count}");
		T(Views[0].Key == "Child/Err", $"鍵應為 Child/Err，實際 {Views[0].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_容器自身是視圖時自己也入列表(obj? O){
		var T = Assert.IsTrue;
		// TypedErr 既是視圖又是容器。
		// 必須把它放進另一個容器, 才看得到「先按視圖收自己、再遞歸收內層」這兩步
		var Root = new StubErrContainer();
		var E = TypedErr.Mk(ErrNode.Mk(null, ["Self"]));
		E.AddErr(new TypedErrView{Key = "Child/Err"});
		Root.Errors.Add(E);
		var Views = Root.ExtractErrViews();
		T(Views.Count == 2, $"視圖數應為 2，實際 {Views.Count}");
		T(Views[0].Key == "Self", $"首項應為 Self，實際 {Views[0].Key}");
		T(Views[1].Key == "Child/Err", $"次項應為 Child/Err，實際 {Views[1].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_錯誤鍵亦被收為視圖(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		var Root = ErrNode.Mk(null, ["User"]);
		Z.Errors.Add(ErrNode.Mk(Root, ["InvalidToken"]));
		var Views = Z.ExtractErrViews();
		T(Views.Count == 1, $"視圖數應為 1，實際 {Views.Count}");
		T(Views[0].Key == "User/InvalidToken", $"鍵應為 User/InvalidToken，實際 {Views[0].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_不可適配之項被忽略(obj? O){
		var T = Assert.IsTrue;
		var Z = new StubErrContainer();
		Z.Errors.Add("數據庫連線失敗");
		Z.Errors.Add(new Exception("爆了"));
		Z.Errors.Add(null);
		Z.Errors.Add(new TypedErrView{Key = "A"});
		var Views = Z.ExtractErrViews();
		// 認不出的錯誤被靜默丟掉是既定職責, 不是缺陷
		T(Views.Count == 1, $"視圖數應為 1，實際 {Views.Count}");
		T(Views[0].Key == "A", $"鍵應為 A，實際 {Views[0].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_自引用不成環(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["SelfCycle"]));
		E.Errors.Add(E);
		var Views = E.ExtractErrViews();
		T(Views.Count == 1, $"視圖數應為 1，實際 {Views.Count}");
		T(Views[0].Key == "SelfCycle", $"鍵應為 SelfCycle，實際 {Views[0].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_兩容器互指不成環(obj? O){
		var T = Assert.IsTrue;
		var A = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		var B = TypedErr.Mk(ErrNode.Mk(null, ["B"]));
		A.Errors.Add(B);
		B.Errors.Add(A);
		var Views = A.ExtractErrViews();
		T(Views.Count == 2, $"視圖數應為 2，實際 {Views.Count}");
		T(Views[0].Key == "B", $"首項應為 B，實際 {Views[0].Key}");
		T(Views[1].Key == "A", $"次項應為 A，實際 {Views[1].Key}");
		return NIL;
	}

	public partial async Task<nil> ExtractErrViews_同一容器出現於兩分支時各展開一次(obj? O){
		var T = Assert.IsTrue;
		var Root = new StubErrContainer();
		var Shared = TypedErr.Mk(ErrNode.Mk(null, ["Shared"]));
		var X = TypedErr.Mk(ErrNode.Mk(null, ["X"]));
		X.Errors.Add(Shared);
		var Y = TypedErr.Mk(ErrNode.Mk(null, ["Y"]));
		Y.Errors.Add(Shared);
		Root.Errors.Add(X);
		Root.Errors.Add(Y);
		var Views = Root.ExtractErrViews();
		// 防環只認「當前這條路徑」, 故兩條不相干的分支各收一次
		T(Views.Count == 4, $"視圖數應為 4，實際 {Views.Count}");
		T(Views[0].Key == "X", $"第 1 項應為 X，實際 {Views[0].Key}");
		T(Views[1].Key == "Shared", $"第 2 項應為 Shared，實際 {Views[1].Key}");
		T(Views[2].Key == "Y", $"第 3 項應為 Y，實際 {Views[2].Key}");
		T(Views[3].Key == "Shared", $"第 4 項應為 Shared，實際 {Views[3].Key}");
		return NIL;
	}
}
