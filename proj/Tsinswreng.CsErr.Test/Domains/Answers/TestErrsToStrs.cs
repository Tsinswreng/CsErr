using Tsinswreng.CsErr;
using Tsinswreng.CsErr.Results;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Answers;

[Doc($$"""
本文件只測 `{{nameof(IAnswerExtn.ErrsToStrs)}}` 這一個被測函數，且只有聲明；
實現見 `TestErrsToStrs.Impl.cs`。
""")]
public partial class TestIAnswerExtn{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterErrsToStrs();

	[Doc("""
	逐項轉成字串。
	""")]
	public partial Task<nil> ErrsToStrs_逐項轉成字串(obj? O);

	[Doc("""
	空錯誤列表返空列表。
	""")]
	public partial Task<nil> ErrsToStrs_空錯誤列表返空列表(obj? O);
}
