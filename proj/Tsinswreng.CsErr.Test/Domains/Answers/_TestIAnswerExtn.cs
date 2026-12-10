using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

[Doc($$"""
`{{nameof(IAnswerExtn)}}` 的測試類主檔：只串起各分片，本檔不寫用例。
""")]
public partial class TestIAnswerExtn : Tester{
	[Doc("""
	掛上各分片。
	""")]
	public override void Init(){
		// 純數據、無副作用；依序只為失敗路徑讀起來更順。
		TestNode.Ordered = true;
		RegisterOkWith();
		RegisterErrsToStrs();
		RegisterDataOrThrow();
	}
}
