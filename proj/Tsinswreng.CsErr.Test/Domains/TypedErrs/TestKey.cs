using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.Key)}}` 這一個被測函數，且只有聲明；
實現見 `TestKey.Impl.cs`。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterKey();

	[Doc("""
	鍵等於型別之全路徑。
	""")]
	public partial Task<nil> TypedErr_Key_鍵等於型別之全路徑(obj? O);

	[Doc("""
	改了型別則鍵跟著變。
	""")]
	public partial Task<nil> TypedErr_Key_改了型別則鍵跟著變(obj? O);
}
