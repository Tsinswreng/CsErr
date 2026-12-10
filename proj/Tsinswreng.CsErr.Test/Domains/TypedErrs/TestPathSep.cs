using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.PathSep)}}` 這一個被測函數，且只有聲明；
實現見 `TestPathSep.Impl.cs`。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterPathSep();

	[Doc("""
	分隔符取自型別。
	""")]
	public partial Task<nil> TypedErr_PathSep_分隔符取自型別(obj? O);

	[Doc("""
	型別的自訂分隔符會被帶出。
	""")]
	public partial Task<nil> TypedErr_PathSep_型別的自訂分隔符會被帶出(obj? O);
}
