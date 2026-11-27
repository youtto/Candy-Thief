using UnityEngine;

public static class ActionResultViewSelfTest
{
    public const string LogPrefix = "[ActionResultView] ";

    public static bool RunAll()
    {
        int failed = 0;
        failed += Expect("성공 왼쪽은 획득 사탕", ActionResultView.LeftLabel(true, 3, 9) == "획득 사탕 +3");
        failed += Expect("실패 왼쪽은 위험도", ActionResultView.LeftLabel(false, 3, 2) == "위험도 +2");
        failed += Expect("턴 감소", ActionResultView.TurnLabel(-1) == "턴 -1");
        failed += Expect("턴 증가", ActionResultView.TurnLabel(1) == "턴 +1");
        failed += Expect("0은 +0", ActionResultView.TurnLabel(0) == "턴 +0" && ActionResultView.LeftLabel(true, 0, 4) == "획득 사탕 +0");
        var named = new PresentedResolve { DisplayName = "사탕 훔치기" };
        failed += Expect("행동 이름을 내러티브에서 뺀다", ActionResultView.NarrativeOf(named, "사탕 훔치기\n주머니에 담았다.") == "주머니에 담았다.");
        failed += Expect("접두어가 아니면 본문을 유지", ActionResultView.NarrativeOf(named, "본문") == "본문");
        if (failed == 0)
            Debug.Log(LogPrefix + "표시 규칙 검사 통과");
        return failed == 0;
    }

    static int Expect(string name, bool ok)
    {
        if (ok)
            return 0;
        Debug.LogError(LogPrefix + "실패: " + name);
        return 1;
    }
}
