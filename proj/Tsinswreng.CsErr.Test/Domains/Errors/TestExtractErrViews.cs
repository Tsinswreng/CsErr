using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Errors;

[Doc($$"""
本文件只測 `{{nameof(I_ErrorsExtn.ExtractErrViews)}}` 這一個被測函數，且只有聲明；
實現見 `TestExtractErrViews.Impl.cs`。
""")]
public partial class TestErrorsExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterExtractErrViews();

	[Doc("""
	空容器返回空列表。
	""")]
	public partial Task<nil> ExtractErrViews_空容器返回空列表(obj? O);

	[Doc("""
	視圖按原序返回。
	""")]
	public partial Task<nil> ExtractErrViews_視圖按原序返回(obj? O);

	[Doc("""
	嵌套容器被攤平。
	""")]
	public partial Task<nil> ExtractErrViews_嵌套容器被攤平(obj? O);

	[Doc("""
	起點容器自己不入列表。
	""")]
	public partial Task<nil> ExtractErrViews_起點容器自己不入列表(obj? O);

	[Doc("""
	容器自身是視圖時，自己也入列表。
	""")]
	public partial Task<nil> ExtractErrViews_容器自身是視圖時自己也入列表(obj? O);

	[Doc("""
	錯誤鍵亦被收為視圖。
	""")]
	public partial Task<nil> ExtractErrViews_錯誤鍵亦被收為視圖(obj? O);

	[Doc("""
	不可適配之項被靜默忽略。
	""")]
	public partial Task<nil> ExtractErrViews_不可適配之項被忽略(obj? O);

	[Doc("""
	自引用不成環。
	""")]
	public partial Task<nil> ExtractErrViews_自引用不成環(obj? O);

	[Doc("""
	兩容器互指不成環。
	""")]
	public partial Task<nil> ExtractErrViews_兩容器互指不成環(obj? O);

	[Doc("""
	同一容器出現於兩分支時各展開一次。
	""")]
	public partial Task<nil> ExtractErrViews_同一容器出現於兩分支時各展開一次(obj? O);
}
