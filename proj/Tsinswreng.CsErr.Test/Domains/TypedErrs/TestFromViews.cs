using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.FromViews)}}` 這一個被測函數，且只有聲明；
實現見 `TestFromViews.Impl.cs`。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterFromViews();

	[Doc("""
	空列表拋出。
	""")]
	public partial Task<nil> TypedErr_FromViews_空列表拋出(obj? O);

	[Doc("""
	首項成返值。
	""")]
	public partial Task<nil> TypedErr_FromViews_首項成返值(obj? O);

	[Doc("""
	餘者進返值的錯誤列表。
	""")]
	public partial Task<nil> TypedErr_FromViews_餘者進返值之錯誤列表(obj? O);
}
