using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

[Doc($$"""
`{{nameof(Answer<int>)}}` 的測試類主檔：只串起各分片，本檔不寫用例。

結構體用例一律以 `{{nameof(IAnswer<int>)}}` 變數持有，
走的是接口（裝箱後的那一份），否則擴展方法改的是副本。
""")]
public partial class TestAnswer : Tester{
	[Doc("""
	掛上各分片。
	""")]
	public override void Init(){
		// 純數據、無副作用；依序只為失敗路徑讀起來更順。
		TestNode.Ordered = true;
		RegisterDefaults();
	}
}
