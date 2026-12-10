using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

// 實現文件：只放 RegisterErrsToStrs 與其用例的實現，聲明見 TestErrsToStrs.cs。
public partial class TestIAnswerExtn{
	public partial void RegisterErrsToStrs(){
		this.AddTestCase(nameof(ErrsToStrs_逐項轉成字串), ErrsToStrs_逐項轉成字串!);
		this.AddTestCase(nameof(ErrsToStrs_空錯誤列表返空列表), ErrsToStrs_空錯誤列表返空列表!);
	}

	public partial async Task<nil> ErrsToStrs_逐項轉成字串(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		A.AddErr("甲");
		A.AddErr(new Exception("乙"));
		var Strs = A.ErrsToStrs();
		T(Strs.Count == 2, $"字串數應為 2，實際 {Strs.Count}");
		T(Strs[0] == "甲", $"第 1 項應為甲，實際 {Strs[0]}");
		T(Strs[1].Contains("乙"), "第 2 項應含異常訊息乙");
		return NIL;
	}

	public partial async Task<nil> ErrsToStrs_空錯誤列表返空列表(obj? O){
		var T = Assert.IsTrue;
		IAnswer<int> A = new Answer<int>();
		T(A.ErrsToStrs().Count == 0, "空錯誤列表應返空列表");
		return NIL;
	}
}
