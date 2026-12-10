using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Serialization;

[Doc($$"""
本文件只測寫出方向：錯誤視圖序列化出來的 JSON 長什麼樣，且只有聲明；
實現見 `TestWireShape.Impl.cs`。

要釘住的有三件：成員名與次序、可空成員的省略規則、具體異常類不會把調試資訊帶上線。
""")]
public partial class TestErrJson{
	[Doc("""
	把本分片的用例掛到測試類的節點上。
	""")]
	public partial void RegisterWireShape();

	[Doc("""
	線形狀固定：五個成員按聲明次序寫出，可空的詳情為空時不出現。
	""")]
	public partial Task<nil> ErrJson_序列化_線形狀固定(obj? O);

	[Doc("""
	詳情為空引用時不寫出該成員，有值時按字串陣列寫出。
	""")]
	public partial Task<nil> ErrJson_序列化_詳情依有無決定寫不寫(obj? O);

	[Doc("""
	按接口聲明型別寫出時，具體異常類的調試資訊與內層錯誤不會跟着上線。
	""")]
	public partial Task<nil> ErrJson_序列化_只寫視圖成員(obj? O);
}
