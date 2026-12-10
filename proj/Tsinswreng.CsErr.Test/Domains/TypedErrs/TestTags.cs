using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.Tags)}}` 這一個被測函數，且只有聲明；
實現見 `TestTags.Impl.cs`。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterTags();

	[Doc("""
	取出的標籤集是副本。
	""")]
	public partial Task<nil> TypedErr_Tags_取出的標籤集是副本(obj? O);

	[Doc("""
	型別無標籤時返空集而非空引用。
	""")]
	public partial Task<nil> TypedErr_Tags_型別無標籤時返空集而非空引用(obj? O);
}
