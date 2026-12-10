using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.Mk)}}` 這一個被測函數，且只有聲明；
實現見 `TestMk.Impl.cs`。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterMk();

	[Doc("""
	型別與參數皆設好。
	""")]
	public partial Task<nil> TypedErrMk_型別與參數皆設好(obj? O);

	[Doc("""
	不帶參數時，參數列表為空集。
	""")]
	public partial Task<nil> TypedErrMk_不帶參數時參數列表為空(obj? O);
}
