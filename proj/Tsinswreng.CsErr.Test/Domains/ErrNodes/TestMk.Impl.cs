using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.ErrNodes;

// 實現文件：只放 RegisterMk 與其用例的實現，聲明見 TestMk.cs。
public partial class TestErrNode{
	public partial void RegisterMk(){
		this.AddTestCase(nameof(Mk_無父節點時全路徑即自身段), Mk_無父節點時全路徑即自身段!);
		this.AddTestCase(nameof(Mk_有父節點時全路徑父先子後), Mk_有父節點時全路徑父先子後!);
		this.AddTestCase(nameof(Mk_多段相對路徑按序展開), Mk_多段相對路徑按序展開!);
		this.AddTestCase(nameof(Mk_不傳標籤時標籤集為空), Mk_不傳標籤時標籤集為空!);
		this.AddTestCase(nameof(Mk_傳入標籤時標籤集含之), Mk_傳入標籤時標籤集含之!);
		this.AddTestCase(nameof(Mk_標籤集不與傳入列表共用), Mk_標籤集不與傳入列表共用!);
		this.AddTestCase(nameof(Mk_路徑分隔符預設為斜槓), Mk_路徑分隔符預設為斜槓!);
	}

	public partial async Task<nil> Mk_無父節點時全路徑即自身段(obj? O){
		var T = Assert.IsTrue;
		var A = ErrNode.Mk(null, ["User"]);
		T(A.ToString() == "User", "全路徑應為 User");
		T(A.Parent is null, "無父節點時 Parent 應為空引用");
		return NIL;
	}

	public partial async Task<nil> Mk_有父節點時全路徑父先子後(obj? O){
		var T = Assert.IsTrue;
		var Root = ErrNode.Mk(null, ["User"]);
		var Leaf = ErrNode.Mk(Root, ["PasswordNotMatch"]);
		T(Leaf.ToString() == "User/PasswordNotMatch", $"全路徑應為 User/PasswordNotMatch，實際 {Leaf}");
		T(ReferenceEquals(Leaf.Parent, Root), "Parent 應指向傳入的父節點");
		return NIL;
	}

	public partial async Task<nil> Mk_多段相對路徑按序展開(obj? O){
		var T = Assert.IsTrue;
		var N = ErrNode.Mk(null, ["A", "B", "C"]);
		T(N.ToString() == "A/B/C", $"全路徑應為 A/B/C，實際 {N}");
		return NIL;
	}

	public partial async Task<nil> Mk_不傳標籤時標籤集為空(obj? O){
		var T = Assert.IsTrue;
		var N = ErrNode.Mk(null, ["A"]);
		// 標籤集不應為空引用, 否則使用方處處要判空
		T(N.Tags is not null, "標籤集不應為空引用");
		T(N.Tags!.Count == 0, $"標籤集應為空，實際 {N.Tags.Count} 個");
		return NIL;
	}

	public partial async Task<nil> Mk_傳入標籤時標籤集含之(obj? O){
		var T = Assert.IsTrue;
		var N = ErrNode.Mk(null, ["A"], ["Public", "BizErr"]);
		T(N.Tags!.Count == 2, $"標籤數應為 2，實際 {N.Tags.Count}");
		T(N.Tags.Contains("Public"), "應含 Public");
		T(N.Tags.Contains("BizErr"), "應含 BizErr");
		return NIL;
	}

	public partial async Task<nil> Mk_標籤集不與傳入列表共用(obj? O){
		var T = Assert.IsTrue;
		var Tags = new List<str>{"Public"};
		var N = ErrNode.Mk(null, ["A"], Tags);
		// 建立之後再改調用方的列表, 不應影響節點自己的標籤集
		Tags.Add("LateAdded");
		T(N.Tags!.Count == 1, $"標籤數應為 1，實際 {N.Tags.Count}");
		T(!N.Tags.Contains("LateAdded"), "不應受調用方後續追加影響");
		return NIL;
	}

	public partial async Task<nil> Mk_路徑分隔符預設為斜槓(obj? O){
		var T = Assert.IsTrue;
		var N = ErrNode.Mk(null, ["A"]);
		T(N.PathSep == ErrNode.DfltPathSep, "分隔符應為預設值");
		T(ErrNode.DfltPathSep == "/", "預設分隔符應為斜槓");
		return NIL;
	}
}
