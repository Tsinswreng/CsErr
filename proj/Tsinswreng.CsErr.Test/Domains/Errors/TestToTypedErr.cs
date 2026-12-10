using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Errors;

[Doc($$"""
本文件只測 `{{nameof(I_ErrorsExtn.ToTypedErr)}}` 這一個被測函數，且只有聲明；
實現見 `TestToTypedErr.Impl.cs`。
""")]
public partial class TestErrorsExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterToTypedErr();

	[Doc("""
	錯誤列表為空時拋出。
	""")]
	public partial Task<nil> ToTypedErr_錯誤列表為空時拋出(obj? O);

	[Doc("""
	首項不可適配時拋出。
	""")]
	public partial Task<nil> ToTypedErr_首項不可適配時拋出(obj? O);

	[Doc("""
	首項為錯誤鍵時，返值的型別全路徑對得上。
	""")]
	public partial Task<nil> ToTypedErr_首項為錯誤鍵時型別全路徑對得上(obj? O);

	[Doc("""
	其餘項原樣進返值的錯誤列表。
	""")]
	public partial Task<nil> ToTypedErr_其餘項原樣進返值之錯誤列表(obj? O);
}
