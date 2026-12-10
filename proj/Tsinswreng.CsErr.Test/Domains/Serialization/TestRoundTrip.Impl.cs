using System.Text.Json;
using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.Serialization;

// 實現文件：只放 RegisterRoundTrip 與其用例的實現，聲明見 TestRoundTrip.cs。
public partial class TestErrJson{
	public partial void RegisterRoundTrip(){
		this.AddTestCase(nameof(ErrJson_往返_鍵參數標籤詳情皆保留), ErrJson_往返_鍵參數標籤詳情皆保留!);
		this.AddTestCase(nameof(ErrJson_往返_參數元素變成JsonElement), ErrJson_往返_參數元素變成JsonElement!);
		this.AddTestCase(nameof(ErrJson_往返_視圖可還原成錯誤), ErrJson_往返_視圖可還原成錯誤!);
	}

	public partial async Task<nil> ErrJson_往返_鍵參數標籤詳情皆保留(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{
			Key = "User/NotFound__",
			PathSep = "/",
			Args = new List<object?>{"user123"},
			Tags = new HashSet<str>{"Private"},
			Details = ["甲", "乙"],
		};
		var Json = ErrJson.Ser.Serialize<IList<ITypedErrView>>([V], ErrJson.ViewsTi);
		var Back = ErrJson.Ser.Deserialize(Json, ErrJson.ConcreteViewsTi)!;
		var 回 = Back[0];
		var 參數 = 回.Args!;
		var 詳情 = 回.Details!;

		T(Back.Count == 1, $"視圖數應為 1，實際 {Back.Count}");
		T(回.Key == "User/NotFound__", $"鍵應保留，實際 {回.Key}");
		T(回.PathSep == "/", $"分隔符應保留，實際 {回.PathSep}");
		T(參數.Count == 1, $"參數數應為 1，實際 {參數.Count}");
		T(回.Tags!.Contains("Private"), "標籤應保留");
		T(詳情.Count == 2, $"詳情條數應為 2，實際 {詳情.Count}");
		T(詳情[1] == "乙", "詳情次序應保留");
		return NIL;
	}

	public partial async Task<nil> ErrJson_往返_參數元素變成JsonElement(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{
			Key = "A",
			Args = new List<object?>{"ことば", 3},
		};
		var Json = ErrJson.Ser.Serialize<IList<ITypedErrView>>([V], ErrJson.ViewsTi);
		var Back = ErrJson.Ser.Deserialize(Json, ErrJson.ConcreteViewsTi)!;
		var 參數 = Back[0].Args!;
		var Arg0 = 參數[0];

		// 這是 System.Text.Json 對聲明型別 object 的既定行為：讀回來是 JsonElement，不是原始型別。
		// 文案只用位置參數時看不出差別；用 {0, number} 這類型別化格式時就會失效。
		T(Arg0 is JsonElement, $"參數元素應為 JsonElement，實際 {Arg0?.GetType().Name}");
		T(Arg0!.ToString() == "ことば", $"字串參數的文字應保留，實際 {Arg0}");
		T(參數[1]!.ToString() == "3", $"整數參數的文字應保留，實際 {參數[1]}");
		return NIL;
	}

	public partial async Task<nil> ErrJson_往返_視圖可還原成錯誤(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{
			Key = "User/NotFound__",
			Args = new List<object?>{"user123"},
		};
		var Json = ErrJson.Ser.Serialize<IList<ITypedErrView>>([V], ErrJson.ViewsTi);
		var Back = ErrJson.Ser.Deserialize(Json, ErrJson.ConcreteViewsTi)!;
		var E = TypedErr.FromView(Back[0]);
		var 參數 = E.Args!;

		T(E.Key == "User/NotFound__", $"鍵應還原，實際 {E.Key}");
		T(參數.Count == 1, $"參數數應還原，實際 {參數.Count}");
		T(參數[0]!.ToString() == "user123", $"參數文字應還原，實際 {參數[0]}");
		return NIL;
	}
}
