using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterFromView 與其用例的實現，聲明見 TestFromView.cs。
public partial class TestTypedErr{
	public partial void RegisterFromView(){
		this.AddTestCase(nameof(TypedErr_FromView_鍵按分隔符拆段且往返不變), TypedErr_FromView_鍵按分隔符拆段且往返不變!);
		this.AddTestCase(nameof(TypedErr_FromView_自訂分隔符被保留), TypedErr_FromView_自訂分隔符被保留!);
		this.AddTestCase(nameof(TypedErr_FromView_參數保留), TypedErr_FromView_參數保留!);
		this.AddTestCase(nameof(TypedErr_FromView_標籤被帶過去), TypedErr_FromView_標籤被帶過去!);
		this.AddTestCase(nameof(TypedErr_FromView_視圖無標籤時標籤集為空而非空引用), TypedErr_FromView_視圖無標籤時標籤集為空而非空引用!);
	}

	public partial async Task<nil> TypedErr_FromView_鍵按分隔符拆段且往返不變(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{Key = "User/PasswordNotMatch", PathSep = "/"};
		var E = TypedErr.FromView(V);
		T(E.Key == "User/PasswordNotMatch", $"鍵應往返不變，實際 {E.Key}");
		T(E.Type.RelaPathSegs.Count == 2, $"段數應為 2，實際 {E.Type.RelaPathSegs.Count}");
		T(E.Type.RelaPathSegs[0] == "User", "第 1 段應為 User");
		T(E.Type.RelaPathSegs[1] == "PasswordNotMatch", "第 2 段應為 PasswordNotMatch");
		return NIL;
	}

	public partial async Task<nil> TypedErr_FromView_自訂分隔符被保留(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{Key = "A.B.C", PathSep = "."};
		var E = TypedErr.FromView(V);
		T(E.PathSep == ".", $"分隔符應保留為 .，實際 {E.PathSep}");
		T(E.Key == "A.B.C", $"鍵應為 A.B.C，實際 {E.Key}");
		return NIL;
	}

	public partial async Task<nil> TypedErr_FromView_參數保留(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{
			Key = "A"
			,Args = new List<obj?>{"p0", 1}
		};
		var E = TypedErr.FromView(V);
		T(E.Args!.Count == 2, $"參數數應為 2，實際 {E.Args.Count}");
		T((str?)E.Args[0] == "p0", "第 1 個參數應為 p0");
		T((int?)E.Args[1] == 1, "第 2 個參數應為 1");
		return NIL;
	}

	public partial async Task<nil> TypedErr_FromView_標籤被帶過去(obj? O){
		var T = Assert.IsTrue;
		var V = new TypedErrView{
			Key = "A"
			,Tags = new HashSet<str>{"Public"}
		};
		var E = TypedErr.FromView(V);
		T(E.Tags!.Contains("Public"), "返值應含 Public 標籤");
		return NIL;
	}

	public partial async Task<nil> TypedErr_FromView_視圖無標籤時標籤集為空而非空引用(obj? O){
		var T = Assert.IsTrue;
		// 由外部反序列化來的視圖可能不帶標籤
		var V = new TypedErrView{Key = "A"};
		V.Tags = null!;
		var E = TypedErr.FromView(V);
		T(E.Tags is not null, "標籤集不應為空引用");
		T(E.Tags!.Count == 0, $"標籤集應為空，實際 {E.Tags.Count} 個");
		return NIL;
	}
}
