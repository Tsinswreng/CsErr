using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.WebAnss;

[Doc($$"""
本文件只測 `{{nameof(WebAns.Mk)}}` 這一個被測函數，且只有聲明；
實現見 `TestMk.Impl.cs`。
""")]
public partial class TestWebAns{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterMk();

	[Doc("""
	設定資料。
	""")]
	public partial Task<nil> WebAnsMk_設定資料(obj? O);

	[Doc("""
	設定錯誤列表。
	""")]
	public partial Task<nil> WebAnsMk_設定錯誤列表(obj? O);
}
