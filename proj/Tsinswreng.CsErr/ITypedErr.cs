namespace Tsinswreng.CsErr;


/// 應用基異常接口
[Doc($@"Base interface for application errors")]
public partial interface ITypedErr
	:ITypedErrView
	,I_Errors//內ʹ錯
{
	[Doc($@"Error type item for classification and key generation")]
	public IErrNode Type{get;set;}
	/// 㕥置 未ToString之原始對象、用于除錯
	
	[Doc($@"
	調試資訊: 未 ToString 之原始對象, 供日誌與排查。
	不是給前端看的 —— 它是 {nameof(ITypedErr)} 獨有的, 不在 {nameof(ITypedErrView)} 上, 故不會過線。
	要給前端看的技術說明, 用 {nameof(ITypedErrViewExtn.AddDetails)} 寫進 {nameof(ITypedErrView.Details)}。
	")]
	public IList<obj?>? DebugInfo{get;set;}
}


public static class ITypedErrExtn{
	
	[Doc($@"
	向 {nameof(ITypedErr.DebugInfo)} 追加若干條調試資訊, 返自身以便鏈式。
	這些物件只進日誌與排查, 不隨視圖過線;
	要讓前端也能看到的技術說明, 用 {nameof(ITypedErrViewExtn.AddDetails)}。
	")]
	public static TSelf AddDebugInfo<TSelf>(
		this TSelf z, params obj?[] Info
	)where TSelf: class, ITypedErr{
		z.DebugInfo ??= new List<object?>();
		z.DebugInfo.AddRange(Info);
		return z;
	}
	
	
	[Doc(@$"把接口適配成實現類。
	因爲 實現類繼承了 Exception, 可直接throw
	")]
	public static TypedErr AsOrToTypedErr(
		this ITypedErr z
	){
		if(z is TypedErr t){
			return t;
		}
		
		// 各欄位照搬(共用同一份引用), 不深拷貝: 本方法只把別的實現換成可直接 throw 的類。
		var R = new TypedErr{
			Type = z.Type,
			Args = z.Args,
			Details = z.Details,
			DebugInfo = z.DebugInfo,
			Errors = z.Errors
		};
		return R;
	}
}

