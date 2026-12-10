using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.FromView)}}` 這一個被測函數，且只有聲明；
實現見 `TestFromView.Impl.cs`。

不測「視圖的 `PathSep` 為空引用」這一情形：那時實作用的是按空白字符拆，
與下一行補的預設分隔符不一致，是否算缺陷尚未定案，故不寫成用例。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterFromView();

	[Doc("""
	鍵按分隔符拆段，且往返不變。
	""")]
	public partial Task<nil> TypedErr_FromView_鍵按分隔符拆段且往返不變(obj? O);

	[Doc("""
	自訂分隔符被保留。
	""")]
	public partial Task<nil> TypedErr_FromView_自訂分隔符被保留(obj? O);

	[Doc("""
	參數保留。
	""")]
	public partial Task<nil> TypedErr_FromView_參數保留(obj? O);

	[Doc("""
	標籤被帶過去。
	""")]
	public partial Task<nil> TypedErr_FromView_標籤被帶過去(obj? O);

	[Doc("""
	視圖無標籤時，返值的標籤集為空集而非空引用。
	""")]
	public partial Task<nil> TypedErr_FromView_視圖無標籤時標籤集為空而非空引用(obj? O);
}
