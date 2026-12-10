using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Serialization;

[Doc($$"""
錯誤視圖的序列化測試類主檔：只串起各分片，本檔不寫用例。

被測的不是某個函數，而是「這套視圖過線之後長什麼樣、還原回來剩什麼」這條契約。
""")]
public partial class TestErrJson : Tester{
	[Doc("""
	掛上各分片。
	""")]
	public override void Init(){
		// 純數據、無副作用；依序只為失敗路徑讀起來更順。
		TestNode.Ordered = true;
		RegisterWireShape();
		RegisterRoundTrip();
	}
}
