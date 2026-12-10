using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Serialization;

// 實現文件：只放 RegisterWireShape 與其用例的實現，聲明見 TestWireShape.cs。
public partial class TestErrJson{
	public partial void RegisterWireShape(){
		this.AddTestCase(nameof(ErrJson_序列化_線形狀固定), ErrJson_序列化_線形狀固定!);
		this.AddTestCase(nameof(ErrJson_序列化_詳情依有無決定寫不寫), ErrJson_序列化_詳情依有無決定寫不寫!);
		this.AddTestCase(nameof(ErrJson_序列化_只寫視圖成員), ErrJson_序列化_只寫視圖成員!);
	}

	public partial async Task<nil> ErrJson_序列化_線形狀固定(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{
			Key = "Web/NetErr",
			Args = new List<object?>{"ことば", 3},
		};
		IList<ITypedErrView> Views = [V];
		var Json = ErrJson.Ser.Serialize(Views, ErrJson.ViewsTi);
		// 成員次序即接口的聲明次序；Tags 預設空集故寫成 []，Details 為空故整項不出現。
		const str Expected = """[{"Key":"Web/NetErr","PathSep":"/","Args":["ことば",3],"Tags":[]}]""";
		T(Json == Expected, $"線形狀已變，實際：{Json}");
		return NIL;
	}

	public partial async Task<nil> ErrJson_序列化_詳情依有無決定寫不寫(obj? O){
		var T = Assert.IsTrue;
		var 無詳情 = new TypedErrView{Key = "A"};
		var Json無 = ErrJson.Ser.Serialize<IList<ITypedErrView>>([無詳情], ErrJson.ViewsTi);
		T(!Json無.Contains("Details"), $"詳情為空時不應寫出，實際：{Json無}");

		var 有詳情 = new TypedErrView{
			Key = "A",
			Details = ["連線被拒", "peer=10.0.0.2"],
		};
		var Json有 = ErrJson.Ser.Serialize<IList<ITypedErrView>>([有詳情], ErrJson.ViewsTi);
		T(Json有.Contains("""Details":["連線被拒","peer=10.0.0.2"]"""), $"詳情應按字串陣列寫出，實際：{Json有}");
		return NIL;
	}

	public partial async Task<nil> ErrJson_序列化_只寫視圖成員(obj? O){
		var T = Assert.IsTrue;
		var E = TypedErr.Mk(ErrNode.Mk(null, ["Web", "NetErr"]))
			.AddDebugInfo("server=db.example.com")
			.AddDetails("連線被拒");
		E.AddErr("內層錯誤原文");
		IList<ITypedErrView> Views = [E];
		var Json = ErrJson.Ser.Serialize(Views, ErrJson.ViewsTi);

		T(Json.Contains("""Key":"Web/NetErr"""), $"鍵應寫出，實際：{Json}");
		T(Json.Contains("""Details":["連線被拒"]"""), $"詳情應寫出，實際：{Json}");
		// 按接口聲明型別寫出時，只寫接口上的成員；具體類多出來的東西一概不進線。
		T(!Json.Contains("DebugInfo"), $"調試資訊不應上線，實際：{Json}");
		T(!Json.Contains("Errors"), $"內層錯誤不應上線，實際：{Json}");
		T(!Json.Contains("StackTrace"), $"堆棧不應上線，實際：{Json}");
		return NIL;
	}
}
