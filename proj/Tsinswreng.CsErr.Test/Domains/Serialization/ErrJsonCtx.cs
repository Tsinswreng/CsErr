namespace CsErr.Test.Domains.Serialization;

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Tsinswreng.CsErr;
using Tsinswreng.CsJson;

[Doc($$"""
序列化測試共用的型別契約與工具。

*為何測試自帶一份 {{nameof(ErrJsonCtx)}}*：被測的 `Tsinswreng.CsErr` 本身不依賴
`System.Text.Json`，上線用的 context 由各應用自己生成。測試若借用某個應用的 context，
就會被那個應用的型別登記牽着走，改應用時測試跟着壞。
故本域只登記自己用的型別，選項則與模板的 `AppJsonCtx.WireOptions` 逐項對齊。

*為何先取 {{nameof(JsonTypeInfo)}} 再交給序列化器*：`GetTypeInfo` 不帶
`RequiresDynamicCode`，AOT 下不產生 IL3050；拿到的 {{nameof(JsonTypeInfo)}} 已綁定
本域的選項，序列化器據此寫出，與應用線上的寫法一致。
""")]
public static class ErrJson{
	/// 線上一律使用的選項：不轉命名、null 略過、原樣輸出中文、掛本域源生成 resolver。
	public static readonly JsonSerializerOptions WireOptions = new JsonSerializerOptions{
		PropertyNamingPolicy = null,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		TypeInfoResolver = ErrJsonCtx.Default,
	};

	/// 本倉統一的 JSON 門面；默認選項即 `WireOptions`。
	public static readonly IJsonSerializer Ser = new Tsinswreng.CsJson.JsonSerializer(WireOptions);

	/// 寫出方向：元素按接口 `ITypedErrView` 聲明，與應用的 `IWebAns.Errors` 同型。
	public static readonly JsonTypeInfo<IList<ITypedErrView>> ViewsTi =
		(JsonTypeInfo<IList<ITypedErrView>>)WireOptions.GetTypeInfo(typeof(IList<ITypedErrView>))!;

	/// 讀入方向：JSON 庫無法實例化接口，故按具體型別 `TypedErrView` 解析。
	public static readonly JsonTypeInfo<IList<TypedErrView>> ConcreteViewsTi =
		(JsonTypeInfo<IList<TypedErrView>>)WireOptions.GetTypeInfo(typeof(IList<TypedErrView>))!;
}

[Doc($$"""
本域要序列化的型別。只登記視圖與它的列表，`TypedErr` 故意不登記：
線上只按接口寫視圖成員，具體異常類不該出現在 JSON 契約裏。

*為何逐個登記標量*：`Args` 的元素宣告型別是 `object`，序列化器按元素實際型別取契約，
沒登記就拋。應用是靠其他 DTO 間接把 `str`／`i32` 帶進 context 的，本域的型別圖太窄，
帶不出標量，故在此顯式登記。
""")]
[JsonSerializable(typeof(TypedErrView))]
[JsonSerializable(typeof(ITypedErrView))]
[JsonSerializable(typeof(IList<ITypedErrView>))]
[JsonSerializable(typeof(IList<TypedErrView>))]
[JsonSerializable(typeof(str))]
[JsonSerializable(typeof(i32))]
[JsonSerializable(typeof(i64))]
[JsonSerializable(typeof(f64))]
[JsonSerializable(typeof(bool))]
public partial class ErrJsonCtx : JsonSerializerContext{
}
