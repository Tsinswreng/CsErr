namespace Tsinswreng.CsErr;


/// 常用于 包於列表ⁿ返前端、及視圖ʸ示ᵣ錯。不含I_Errors, IErrItem
/// 勿蔿佢叶ISerializable、緣有自定義異常類 恐 同時繼承Exception及叶斯接口
[Doc($@"
只讀的異常視圖
爲序列化場景考慮
View interface for errors, used in API responses.
Excludes {nameof(I_Errors)} and {nameof(IErrNode)} for serialization.")]
public interface ITypedErrView:IErr{
	[Doc($@"Full path key
	#Eg[`User/PasswordNotMatch`]
	#Eg[`User/InvalidToken`]
	#Eg[`Word/Word__NotBelongToLang__`]
	")]
	
	public str Key{get;}
	
	[Doc(@$"
	#Eg[
	When we have there for {nameof(Key)}:
	- `User/PasswordNotMatch`
	- `User/InvalidToken`
	then the {nameof(PathSep)} should be `/`
	]
	")]
	public str? PathSep{get;}
	
	[Doc($@"Arguments for error message template.
	
	元素選obj更靈活,
	在途中捕獲TypedErr旹亦可讀其Args。
	參數填入文案模板旹只需在末步驟轉str即可。
	")]
	public IList<obj?>? Args { get; }
	[Doc($@"Set of string tags for categorization.
	
	保持元素類型潙str洏非obj,
	因會用于比較。
	若用obj, 則爲按地址比較,
	序列化後則無法比
	")]
	public ISet<str>? Tags{get;}
	
	[Doc($@"
	作者認可示予前端的技術說明, 逐條追加、原樣展示(常用於「默認隱藏、點開才顯示」)。
	它不是業務文案: 不做 i18n、不保證穩定、不是給終端用戶的措辭;
	業務文案仍走 {nameof(Key)} ＋ {nameof(Args)}。
	默認 null ＝ 不傳。調試用的原始物件請放 {nameof(ITypedErr.DebugInfo)}, 那不會過線。
	可寫是爲了 {nameof(ITypedErrViewExtn.AddDetails)} 能在 null 時惰性建立列表。
	")]
	public IList<str>? Details{get;set;}
}


[Doc($@"Default implementation of {nameof(ITypedErrView)}")]
public class TypedErrView:ITypedErrView{
	[Impl(typeof(ITypedErrView))]
	public str Key{get;set;} = "";
	
	[Impl(typeof(ITypedErrView))]
	public str PathSep{get;set;} = "/";
	
	[Impl(typeof(ITypedErrView))]
	public IList<obj?>? Args { get; set; }
	
	[Impl(typeof(ITypedErrView))]
	public ISet<str> Tags { get; set; } = new HashSet<str>();
	
	[Impl(typeof(ITypedErrView))]
	public IList<str>? Details { get; set; }
}


public static class ITypedErrViewExtn{
	[Doc($@"
	向 {nameof(ITypedErrView.Details)} 追加若干條技術說明, 返自身以便鏈式。
	與 {nameof(ITypedErrExtn.AddDebugInfo)} 的分工: 這裏寫的會隨視圖過線、被前端看到,
	故只放作者已認可示人的東西; 調試用的原始物件走 {nameof(ITypedErr.DebugInfo)}。
	#Eg[
	```cs
	throw KeysErr.Web.NetErr.ToErr().AddDetails(Ex.ToString());
	```
	]
	")]
	public static TSelf AddDetails<TSelf>(
		this TSelf z, params str[] Details
	)where TSelf : class, ITypedErrView{
		z.Details ??= new List<str>();
		z.Details.AddRange(Details);
		return z;
	}
}
