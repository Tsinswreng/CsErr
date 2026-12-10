using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

// 實現文件：只放 RegisterDefaults 與其用例的實現，聲明見 TestDefaults.cs。
public partial class TestAnswer{
	public partial void RegisterDefaults(){
		this.AddTestCase(nameof(Answer_新建時未成功), Answer_新建時未成功!);
		this.AddTestCase(nameof(Answer_新建時資料為預設值), Answer_新建時資料為預設值!);
		this.AddTestCase(nameof(Answer_新建時錯誤列表為空集而非空引用), Answer_新建時錯誤列表為空集而非空引用!);
	}

	public partial async Task<nil> Answer_新建時未成功(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		// 默認未成功: 調用方不檢查就會漏掉錯誤, 這是刻意的取捨
		T(!A.Ok, "新建時 Ok 應為假");
		return NIL;
	}

	public partial async Task<nil> Answer_新建時資料為預設值(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		T(A.Data == 0, $"資料應為型別預設值 0，實際 {A.Data}");
		return NIL;
	}

	public partial async Task<nil> Answer_新建時錯誤列表為空集而非空引用(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		var Errs = A.Errors;
		T(Errs is not null, "錯誤列表不應為空引用");
		T(Errs!.Count == 0, $"錯誤列表應為空，實際 {Errs.Count} 條");
		return NIL;
	}
}
