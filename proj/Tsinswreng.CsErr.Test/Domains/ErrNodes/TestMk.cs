using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrNodes;

[Doc($$"""
本文件只測 `{{nameof(ErrNode.Mk)}}` 這一個被測函數，且只有聲明；
實現見 `TestMk.Impl.cs`。
""")]
public partial class TestErrNode{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterMk();

	[Doc("""
	無父節點時，全路徑即自身那一段。
	""")]
	public partial Task<nil> Mk_無父節點時全路徑即自身段(obj? O);

	[Doc("""
	有父節點時，全路徑父先子後，且父引用指向傳入的節點。
	""")]
	public partial Task<nil> Mk_有父節點時全路徑父先子後(obj? O);

	[Doc("""
	一次傳多段相對路徑時，按傳入次序展開。
	""")]
	public partial Task<nil> Mk_多段相對路徑按序展開(obj? O);

	[Doc("""
	不傳標籤時，標籤集為空集而非空引用。
	""")]
	public partial Task<nil> Mk_不傳標籤時標籤集為空(obj? O);

	[Doc("""
	傳入標籤時，標籤集包含之。
	""")]
	public partial Task<nil> Mk_傳入標籤時標籤集含之(obj? O);

	[Doc("""
	標籤集是複本，建立後再改調用方的列表不影響節點。
	""")]
	public partial Task<nil> Mk_標籤集不與傳入列表共用(obj? O);

	[Doc("""
	路徑分隔符預設為 `/`。
	""")]
	public partial Task<nil> Mk_路徑分隔符預設為斜槓(obj? O);
}
