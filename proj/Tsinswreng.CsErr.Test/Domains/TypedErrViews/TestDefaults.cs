using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrViews;

[Doc($$"""
本文件只測 `{{nameof(TypedErrView)}}` 各成員的預設值，且只有聲明；
實現見 `TestDefaults.Impl.cs`。

預設值是序列化場景的契約，故合在一檔；要測某成員的行為時另開分片。
""")]
public partial class TestTypedErrView{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterDefaults();

	[Doc("""
	鍵預設為空字串而非空引用。
	""")]
	public partial Task<nil> TypedErrView_鍵預設為空字串而非空引用(obj? O);

	[Doc("""
	路徑分隔符預設為斜槓。
	""")]
	public partial Task<nil> TypedErrView_路徑分隔符預設為斜槓(obj? O);

	[Doc("""
	參數預設為空引用。
	""")]
	public partial Task<nil> TypedErrView_參數預設為空引用(obj? O);

	[Doc("""
	標籤集預設為空集而非空引用。
	""")]
	public partial Task<nil> TypedErrView_標籤集預設為空集而非空引用(obj? O);
}
