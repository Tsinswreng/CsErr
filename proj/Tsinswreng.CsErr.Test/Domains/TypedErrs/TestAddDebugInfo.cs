using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(ITypedErrExtn.AddDebugInfo)}}` 這一個被測函數，且只有聲明；
實現見 `TestAddDebugInfo.Impl.cs`。
""")]
public partial class TestITypedErrExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterAddDebugInfo();

	[Doc("""
	追加而非覆蓋。
	""")]
	public partial Task<nil> AddDebugInfo_追加而非覆蓋(obj? O);

	[Doc("""
	調試資訊為空引用時自動建立。
	""")]
	public partial Task<nil> AddDebugInfo_調試資訊為空引用時自動建立(obj? O);

	[Doc("""
	返自身以便鏈式。
	""")]
	public partial Task<nil> AddDebugInfo_返回自身以便鏈式(obj? O);
}
