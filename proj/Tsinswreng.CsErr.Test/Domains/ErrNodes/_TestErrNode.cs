using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrNodes;

[Doc($$"""
`{{nameof(ErrNode)}}` 的測試類主檔：只串起各分片，本檔不寫用例。

一個被測函數配一個分片文件，用例寫在分片的 `.Impl.cs` 裏。
""")]
public partial class TestErrNode : Tester{
	[Doc("""
	掛上各分片；分片自己往本測試類的節點上掛用例。

	MkB／MkS 對應的 API 已從庫中移除，其用例整檔 `#if false`，故不再註冊。
	""")]
	public override void Init(){
		// 錯誤鍵是純數據、無副作用；設依序只為讓失敗輸出的路徑按聲明次序讀起來更順。
		TestNode.Ordered = true;
		RegisterMk();
	}
}
