using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

[Doc($$"""
本文件只測 `{{nameof(TypedErr.ToString)}}` 這一個被測函數，且只有聲明；
實現見 `TestToString.Impl.cs`。

不鎖首行文案：`Mk` 不設 `Message`，首行是 CLR 的默認訊息，不是本庫的契約。
""")]
public partial class TestTypedErr{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterToString();

	[Doc("""
	內層錯誤的文字出現於輸出。
	""")]
	public partial Task<nil> TypedErr_ToString_內層錯誤之文字出現於輸出(obj? O);

	[Doc("""
	無內容時亦不拋出。
	""")]
	public partial Task<nil> TypedErr_ToString_無內容時亦不拋出(obj? O);
}
