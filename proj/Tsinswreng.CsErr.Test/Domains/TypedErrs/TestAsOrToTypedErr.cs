using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(ITypedErrExtn.AsOrToTypedErr)}}` 這一個被測函數，且只有聲明；
實現見 `TestAsOrToTypedErr.Impl.cs`。
""")]
public partial class TestITypedErrExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterAsOrToTypedErr();

	[Doc("""
	已是實現類則原樣返回同一個引用。
	""")]
	public partial Task<nil> AsOrToTypedErr_已是實現類則原樣返回(obj? O);

	[Doc("""
	別的實現之各欄位被照搬。
	""")]
	public partial Task<nil> AsOrToTypedErr_別的實現之各欄位被照搬(obj? O);
}
