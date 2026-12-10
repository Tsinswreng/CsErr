using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Errors;

[Doc($$"""
本文件只測 `{{nameof(I_ErrorsExtn.AddErr)}}` 這一個被測函數，且只有聲明；
實現見 `TestAddErr.Impl.cs`。
""")]
public partial class TestErrorsExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterAddErr();

	[Doc("""
	加入後錯誤列表含該項。
	""")]
	public partial Task<nil> AddErr_加入後錯誤列表含該項(obj? O);

	[Doc("""
	錯誤列表為空引用時自動建立。
	""")]
	public partial Task<nil> AddErr_錯誤列表為空引用時自動建立(obj? O);

	[Doc("""
	返自身以便鏈式。
	""")]
	public partial Task<nil> AddErr_返回自身以便鏈式(obj? O);

	[Doc("""
	對 Answer 加錯誤只記理由，不動 Ok 旗標。
	""")]
	public partial Task<nil> AddErr_對Answer加錯誤只記理由不動Ok(obj? O);
}
