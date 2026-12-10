using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

[Doc($$"""
本文件只測 `{{nameof(Answer<int>)}}` 的預設值，且只有聲明；
實現見 `TestDefaults.Impl.cs`。
""")]
public partial class TestAnswer{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterDefaults();

	[Doc("""
	新建時未成功。
	""")]
	public partial Task<nil> Answer_新建時未成功(obj? O);

	[Doc("""
	新建時資料為型別預設值。
	""")]
	public partial Task<nil> Answer_新建時資料為預設值(obj? O);

	[Doc("""
	新建時錯誤列表為空集而非空引用。
	""")]
	public partial Task<nil> Answer_新建時錯誤列表為空集而非空引用(obj? O);
}
