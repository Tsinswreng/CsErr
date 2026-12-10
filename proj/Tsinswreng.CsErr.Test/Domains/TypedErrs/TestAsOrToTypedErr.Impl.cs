using Tsinswreng.CsErr;
using Tsinswreng.CsTreeTest;

namespace CsErr.Test.Domains.TypedErrs;

// 實現文件：只放 RegisterAsOrToTypedErr 與其用例的實現，聲明見 TestAsOrToTypedErr.cs。
public partial class TestITypedErrExtn{
	public partial void RegisterAsOrToTypedErr(){
		this.AddTestCase(nameof(AsOrToTypedErr_已是實現類則原樣返回), AsOrToTypedErr_已是實現類則原樣返回!);
		this.AddTestCase(nameof(AsOrToTypedErr_別的實現之各欄位被照搬), AsOrToTypedErr_別的實現之各欄位被照搬!);
	}

	public partial async Task<nil> AsOrToTypedErr_已是實現類則原樣返回(obj? O){
		var T = Assert.IsTrue;
		ITypedErr Z = TypedErr.Mk(ErrNode.Mk(null, ["A"]));
		// 同一個引用, 不再造一個
		T(ReferenceEquals(Z.AsOrToTypedErr(), Z), "應原樣返回同一個引用");
		return NIL;
	}

	public partial async Task<nil> AsOrToTypedErr_別的實現之各欄位被照搬(obj? O){
		var T = Assert.IsTrue;
		var K = ErrNode.Mk(null, ["A"]);
		var Stub = new StubTypedErr{
			Type = K
			,Args = new List<obj?>{"p"}
			,DebugInfo = new List<obj?>{"d"}
			,Errors = new List<obj?>{"e"}
			,Details = ["F"]
		};
		var E = ((ITypedErr)Stub).AsOrToTypedErr();
		T(!ReferenceEquals(E, Stub), "應造一個新的實現類");
		T(ReferenceEquals(E.Type, K), "型別應照搬");
		T(ReferenceEquals(E.Args, Stub.Args), "參數列表應照搬同一引用");
		T(ReferenceEquals(E.DebugInfo, Stub.DebugInfo), "調試資訊應照搬同一引用");
		T(ReferenceEquals(E.Errors, Stub.Errors), "錯誤列表應照搬同一引用");
		T(ReferenceEquals(E.Details, Stub.Details), "技術詳情應照搬同一引用");
		return NIL;
	}
}
