using CsErr.Test.Domains.Answers;
using CsErr.Test.Domains.ErrNodes;
using CsErr.Test.Domains.Errors;
using CsErr.Test.Domains.ErrViews;
using CsErr.Test.Domains.Serialization;
using CsErr.Test.Domains.TypedErrViews;
using CsErr.Test.Domains.TypedErrs;
using CsErr.Test.Domains.WebAnss;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test;

[Doc($$"""
本程序集對外的入口：只產出測試樹，不執行測試。

被測的庫有兩個：`Tsinswreng.CsErr` 與 `Tsinswreng.CsErr.Results`；
執行入口在 `{{nameof(Program)}}`。
""")]
public static class CsErrTest{
	[Doc("""
	建出本程序集的整棵測試樹。

	#Rtn[測試樹的根節點；只建樹，不跑用例]
	""")]
	public static ITestNode MkTree(){
		var Tester = new CsErrTester();
		// 根節點名取程序集名，被上層收編時才不會與上層的根重名。
		Tester.TestNode = new TestNode{
			UniqName = "Tsinswreng.CsErr.Test",
		};
		// 先把各測試類掛完，再標記已初始化。
		Tester.Init();
		// 根節點由本方法手工建立，框架不會代為設置這個旗標。
		Tester.Inited = true;
		return Tester.TestNode;
	}
}

[Doc("""
本程序集的組裝器：只掛測試類，不寫用例。

一個被測類配一個測試類，用例寫在各自的測試類裏。
""")]
public class CsErrTester : Tester{
	[Doc("""
	把本程序集要跑的各測試類掛到根節點下。
	""")]
	public override void Init(){
		// 錯誤鍵與錯誤視圖
		this.AddTester<TestErrNode>();
		this.AddTester<TestErrNodeExtn>();
		this.AddTester<TestErrView>();
		this.AddTester<TestTypedErrView>();
		// 錯誤容器
		this.AddTester<TestErrorsExtn>();
		// 具型別異常
		this.AddTester<TestTypedErr>();
		this.AddTester<TestITypedErrExtn>();
		// 返值包裝
		this.AddTester<TestAnswer>();
		this.AddTester<TestIAnswerExtn>();
		this.AddTester<TestWebAns>();
		this.AddTester<TestWebAnsExtn>();
		// 過線契約
		this.AddTester<TestErrJson>();
	}
}
