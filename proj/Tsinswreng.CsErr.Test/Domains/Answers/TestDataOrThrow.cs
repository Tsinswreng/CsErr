using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

[Doc($$"""
本文件只測 `{{nameof(IAnswerExtn.DataOrThrow)}}` 這一個被測函數，且只有聲明；
實現見 `TestDataOrThrow.Impl.cs`。

「未成功時拋出」只驗證有拋，不鎖異常型別：
錯誤若是字串，內部走 `ToTypedErr` 會因首項不可適配而拋普通 `Exception`，
那是不是缺陷尚未定案。
""")]
public partial class TestIAnswerExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterDataOrThrow();

	[Doc("""
	成功時返資料。
	""")]
	public partial Task<nil> AnswerDataOrThrow_成功時返資料(obj? O);

	[Doc("""
	未成功時拋出。
	""")]
	public partial Task<nil> AnswerDataOrThrow_未成功時拋出(obj? O);
}
