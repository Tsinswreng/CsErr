using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Serialization;

[Doc($$"""
本文件只測往返方向：序列化再反序列化之後，視圖還剩下什麼，且只有聲明；
實現見 `TestRoundTrip.Impl.cs`。
""")]
public partial class TestErrJson{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterRoundTrip();

	[Doc("""
	往返之後，鍵、參數、標籤、詳情都保留。
	""")]
	public partial Task<nil> ErrJson_往返_鍵參數標籤詳情皆保留(obj? O);

	[Doc("""
	往返之後，參數元素的執行期型別是 JsonElement，不再是後端放進去的原始型別。
	""")]
	public partial Task<nil> ErrJson_往返_參數元素變成JsonElement(obj? O);

	[Doc("""
	往返回來的視圖可以還原成錯誤，鍵與參數對得上。
	""")]
	public partial Task<nil> ErrJson_往返_視圖可還原成錯誤(obj? O);
}
