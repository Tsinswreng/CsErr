using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

// 實現文件：只放 RegisterOkWith 與其用例的實現，聲明見 TestOkWith.cs。
public partial class TestIAnswerExtn{
	public partial void RegisterOkWith(){
		this.AddTestCase(nameof(OkWith_設資料並置為成功), OkWith_設資料並置為成功!);
		this.AddTestCase(nameof(OkWith_不帶資料時用型別預設值), OkWith_不帶資料時用型別預設值!);
	}

	public partial async Task<nil> OkWith_設資料並置為成功(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		var Back = A.OkWith(42);
		T(A.Ok, "Ok 應被置為真");
		T(A.Data == 42, $"資料應為 42，實際 {A.Data}");
		T(ReferenceEquals(Back, A), "應返回同一個應答引用");
		return NIL;
	}

	public partial async Task<nil> OkWith_不帶資料時用型別預設值(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		A.OkWith();
		T(A.Ok, "Ok 應被置為真");
		T(A.Data == 0, $"資料應為型別預設值 0，實際 {A.Data}");
		return NIL;
	}
}
