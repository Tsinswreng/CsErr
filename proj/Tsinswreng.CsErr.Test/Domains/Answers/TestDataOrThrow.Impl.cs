using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

// 實現文件：只放 RegisterDataOrThrow 與其用例的實現，聲明見 TestDataOrThrow.cs。
public partial class TestIAnswerExtn{
	public partial void RegisterDataOrThrow(){
		this.AddTestCase(nameof(AnswerDataOrThrow_成功時返資料), AnswerDataOrThrow_成功時返資料!);
		this.AddTestCase(nameof(AnswerDataOrThrow_未成功時拋出), AnswerDataOrThrow_未成功時拋出!);
	}

	public partial async Task<nil> AnswerDataOrThrow_成功時返資料(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		A.OkWith(7);
		T(A.DataOrThrow() == 7, "成功時應返資料 7");
		return NIL;
	}

	public partial async Task<nil> AnswerDataOrThrow_未成功時拋出(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		A.AddErr("失敗原因");
		var Threw = false;
		try{
			A.DataOrThrow();
		}catch(Exception){
			Threw = true;
		}
		T(Threw, "未成功時應拋出");
		return NIL;
	}
}
