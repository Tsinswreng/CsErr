using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrViews;

[Doc($$"""
本文件只測 `{{nameof(ErrView.AsOrToErrView)}}` 這一個被測函數，且只有聲明；
實現見 `TestAsOrToErrView.Impl.cs`。
""")]
public partial class TestErrView{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterAsOrToErrView();

	[Doc("""
	本來就是視圖的，原樣返回同一個引用。
	""")]
	public partial Task<nil> AsOrToErrView_本來就是視圖的原樣返回(obj? O);

	[Doc("""
	錯誤鍵的全路徑成為視圖之鍵。
	""")]
	public partial Task<nil> AsOrToErrView_錯誤鍵之全路徑成為視圖之鍵(obj? O);

	[Doc("""
	錯誤鍵的標籤被複製到視圖，改視圖不連帶改到錯誤鍵。
	""")]
	public partial Task<nil> AsOrToErrView_錯誤鍵之標籤被複製(obj? O);

	[Doc("""
	錯誤鍵無標籤時，視圖的標籤集為空集而非空引用。
	""")]
	public partial Task<nil> AsOrToErrView_錯誤鍵無標籤時視圖之標籤為空集(obj? O);

	[Doc("""
	裸字串不可適配成視圖。
	""")]
	public partial Task<nil> AsOrToErrView_字串不可適配(obj? O);

	[Doc("""
	裸異常不可適配成視圖。
	""")]
	public partial Task<nil> AsOrToErrView_裸異常不可適配(obj? O);

	[Doc("""
	空值不可適配成視圖。
	""")]
	public partial Task<nil> AsOrToErrView_空值不可適配(obj? O);
}
