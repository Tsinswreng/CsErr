using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

[Doc($$"""
本文件只測 `{{nameof(IAnswerExtn.OkWith)}}` 這一個被測函數，且只有聲明；
實現見 `TestOkWith.Impl.cs`。
""")]
public partial class TestIAnswerExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterOkWith();

	[Doc("""
	設資料並置為成功。
	""")]
	public partial Task<nil> OkWith_設資料並置為成功(obj? O);

	[Doc("""
	不帶資料時用型別預設值。
	""")]
	public partial Task<nil> OkWith_不帶資料時用型別預設值(obj? O);
}
