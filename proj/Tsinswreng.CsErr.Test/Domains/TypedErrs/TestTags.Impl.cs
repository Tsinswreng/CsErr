using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterTags 與其用例的實現，聲明見 TestTags.cs。
public partial class TestTypedErr{
	public partial void RegisterTags(){
		this.AddTestCase(nameof(TypedErr_Tags_取出的標籤集是副本), TypedErr_Tags_取出的標籤集是副本!);
		this.AddTestCase(nameof(TypedErr_Tags_型別無標籤時返空集而非空引用), TypedErr_Tags_型別無標籤時返空集而非空引用!);
	}

	public partial async Task<nil> TypedErr_Tags_取出的標籤集是副本(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"], ["Public"]);
		var E = TypedErr.Mk(K);
		var Got = E.Tags!;
		Got.Add("OnlyInCopy");
		// 每次取出都是新集合, 改它不應影響型別上的標籤
		T(E.Tags!.Count == 1, $"標籤數應為 1，實際 {E.Tags.Count}");
		T(!E.Tags.Contains("OnlyInCopy"), "改副本不應影響再次取出的標籤集");
		T(!K.Tags!.Contains("OnlyInCopy"), "改副本不應污染型別的標籤集");
		return NIL;
	}

	public partial async Task<nil> TypedErr_Tags_型別無標籤時返空集而非空引用(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		K.Tags = null;
		var E = TypedErr.Mk(K);
		T(E.Tags is not null, "標籤集不應為空引用");
		T(E.Tags!.Count == 0, $"標籤集應為空，實際 {E.Tags.Count} 個");
		return NIL;
	}
}
