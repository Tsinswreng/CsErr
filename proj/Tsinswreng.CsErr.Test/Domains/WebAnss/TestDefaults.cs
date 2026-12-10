using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.WebAnss;

[Doc($$"""
本文件只測 `{{nameof(WebAns<obj>)}}` 的預設值，且只有聲明；
實現見 `TestDefaults.Impl.cs`。
""")]
public partial class TestWebAns{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterDefaults();

	[Doc("""
	新建時資料與錯誤皆為空引用。
	""")]
	public partial Task<nil> WebAns_新建時資料與錯誤皆為空引用(obj? O);
}
