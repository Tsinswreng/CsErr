using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrNodes;

[Doc($$"""
本文件只測 `{{nameof(ErrNodeExtn.ToErr)}}` 這一個被測函數，且只有聲明；
實現見 `TestToErr.Impl.cs`。
""")]
public partial class TestErrNodeExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterToErr();

	[Doc("""
	不帶參數時，返值的參數列表為空集。
	""")]
	public partial Task<nil> ToErr_不帶參數時參數列表為空(obj? O);

	[Doc("""
	返值的型別就是該錯誤鍵本身，不是複製品。
	""")]
	public partial Task<nil> ToErr_型別即該錯誤鍵本身(obj? O);

	[Doc("""
	帶參數時，參數按傳入次序保留。
	""")]
	public partial Task<nil> ToErr_帶參數時依序保留(obj? O);
}
