using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.WebAnss;

[Doc($$"""
本文件只測 `{{nameof(WebAnsExtn.DataOrThrow)}}` 這一個被測函數，且只有聲明；
實現見 `TestDataOrThrow.Impl.cs`。

只測無錯誤那條路：有錯誤時實作先 `FromViews` 再 `ToTypedErr`，
錯誤恰好一條時返值的錯誤列表為空，`ToTypedErr` 會拋「列表為空」，
這是不是缺陷尚未定案，故不寫成用例。
""")]
public partial class TestWebAnsExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterDataOrThrow();

	[Doc("""
	無錯誤時返資料。
	""")]
	public partial Task<nil> WebAnsDataOrThrow_無錯誤時返資料(obj? O);

	[Doc("""
	錯誤列表為空集時返資料。
	""")]
	public partial Task<nil> WebAnsDataOrThrow_錯誤列表為空集時返資料(obj? O);
}
