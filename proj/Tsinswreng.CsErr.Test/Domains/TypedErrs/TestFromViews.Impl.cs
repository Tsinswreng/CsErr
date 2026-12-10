using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterFromViews 與其用例的實現，聲明見 TestFromViews.cs。
public partial class TestTypedErr{
	public partial void RegisterFromViews(){
		this.AddTestCase(nameof(TypedErr_FromViews_空列表拋出), TypedErr_FromViews_空列表拋出!);
		this.AddTestCase(nameof(TypedErr_FromViews_首項成返值), TypedErr_FromViews_首項成返值!);
		this.AddTestCase(nameof(TypedErr_FromViews_餘者進返值之錯誤列表), TypedErr_FromViews_餘者進返值之錯誤列表!);
	}

	public partial async Task<nil> TypedErr_FromViews_空列表拋出(obj? O){
		var T = Assert.IsTrue;
		var Threw = false;
		try{
			TypedErr.FromViews([]);
		}catch(Exception){
			Threw = true;
		}
		T(Threw, "空列表應拋出");
		return NIL;
	}

	public partial async Task<nil> TypedErr_FromViews_首項成返值(obj? O){
		var T = Assert.IsTrue;
		var Views = new List<ITypedErrView>{
			new TypedErrView{Key = "A"}
			,new TypedErrView{Key = "B"}
		};
		var E = TypedErr.FromViews(Views);
		T(E.Key == "A", $"返值之鍵應取首項 A，實際 {E.Key}");
		return NIL;
	}

	public partial async Task<nil> TypedErr_FromViews_餘者進返值之錯誤列表(obj? O){
		var T = Assert.IsTrue;
		var Views = new List<ITypedErrView>{
			new TypedErrView{Key = "A"}
			,new TypedErrView{Key = "B"}
			,new TypedErrView{Key = "C"}
		};
		var E = TypedErr.FromViews(Views);
		T(E.Errors.Count == 2, $"錯誤數應為 2，實際 {E.Errors.Count}");
		T(((TypedErr)E.Errors[0]!).Key == "B", "第 1 項應為 B");
		T(((TypedErr)E.Errors[1]!).Key == "C", "第 2 項應為 C");
		return NIL;
	}
}
