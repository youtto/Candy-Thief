using UnityEngine;

public static class LowTurnWarningSelfTest
{
    const string LogPrefix = "[LowTurn] ";

    public static bool RunAll(CsvDatabase database)
    {
        if (database == null || !database.Loaded || database.HasErrors)
        {
            Debug.LogError(LogPrefix + "자가 검사 실패: CsvDatabase가 준비되지 않았습니다.");
            return false;
        }

        RunState previous = RunState.Current;
        int failed = 0;
        failed += Expect("1 6턴에서 5턴은 계속 뒤에 표시", TestCrossToFive(database));
        failed += Expect("2 확인은 경고만 닫는다", TestConfirmClosesOnly(database));
        failed += Expect("3 이미 5 이하이면 다시 표시하지 않음", TestNoRepeat(database));
        failed += Expect("4 7턴에서 4턴도 표시", TestCrossFromSeven(database));
        failed += Expect("5 종료된 행동은 경고 없이 최종 결과", TestEndedSkips(database));
        failed += Expect("6 재도전 바인딩은 다시 표시", TestRebindResets(database));
        failed += Expect("7 탈출 준비 버튼은 기존 안내", TestEscapeButtonUnchanged(database));

        RunState.Current = previous;
        if (failed == 0)
        {
            Debug.Log(LogPrefix + "자가 검사 7건 통과");
            return true;
        }

        Debug.LogError(LogPrefix + "자가 검사 실패: " + failed + "건");
        return false;
    }

    static int Expect(string name, bool passed)
    {
        if (passed)
        {
            Debug.Log(LogPrefix + "PASS " + name);
            return 0;
        }

        Debug.LogError(LogPrefix + "FAIL " + name);
        return 1;
    }

    static bool TestCrossToFive(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (!SetTurns(run, 6) || !hud.TryChoose("ACT_003", false))
                return false;
            if (!hud.IsPresenting || hud.LowTurnWarningOpen)
                return false;
            if (!hud.TryContinueResult())
                return false;
            return hud.LowTurnWarningOpen
                && !hud.IsPresenting
                && hud.LowTurnWarning.TurnsValue == run.RemainingTurns.ToString()
                && run.RemainingTurns == 5
                && hud.LowTurnWarning.Title == V02LowTurnWarning.TitleCopy
                && hud.LowTurnWarning.Body == V02LowTurnWarning.BodyCopy
                && hud.LowTurnWarning.TurnsCaption == V02LowTurnWarning.TurnsCaptionCopy
                && hud.LowTurnWarning.ConfirmLabel == V02LowTurnWarning.ConfirmCopy;
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool TestConfirmClosesOnly(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (!SetTurns(run, 6) || !PlayAndContinue(hud, "ACT_003") || !hud.LowTurnWarningOpen)
                return false;
            int turns = run.RemainingTurns;
            int candy = run.Candy;
            int alert = run.Alert;
            string phase = run.CurrentPhase;
            int epoch = run.ChoiceEpoch;
            hud.LowTurnWarning.ConfirmButton.onClick.Invoke();
            return !hud.LowTurnWarningOpen
                && run.RemainingTurns == turns
                && run.Candy == candy
                && run.Alert == alert
                && run.CurrentPhase == phase
                && run.ChoiceEpoch == epoch
                && run.Status == RunStatus.InProgress
                && !hud.EscapePrepNoticeOpen;
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool TestNoRepeat(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (!SetTurns(run, 6) || !PlayAndContinue(hud, "ACT_003") || !hud.LowTurnWarningOpen)
                return false;
            hud.LowTurnWarning.ConfirmButton.onClick.Invoke();
            if (hud.LowTurnWarningOpen || !PlayAndContinue(hud, "ACT_003"))
                return false;
            if (run.RemainingTurns != 4 || hud.LowTurnWarningOpen)
                return false;
            if (!SetTurns(run, 3) || !PlayAndContinue(hud, "ACT_003"))
                return false;
            return run.RemainingTurns == 2 && !hud.LowTurnWarningOpen;
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool TestCrossFromSeven(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (!SetTurns(run, 7) || !PlayAndContinue(hud, "ACT_001"))
                return false;
            return hud.LowTurnWarningOpen
                && run.RemainingTurns == 4
                && hud.LowTurnWarning.TurnsValue == "4";
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool TestEndedSkips(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (!SetTurns(run, 1) || !hud.TryChoose("ACT_003", false))
                return false;
            if (!hud.IsPresenting || hud.LowTurnWarningOpen || !run.IsEnded)
                return false;
            if (!hud.TryContinueResult())
                return false;
            return !hud.LowTurnWarningOpen
                && hud.OperationResult != null
                && hud.OperationResult.IsOpen;
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool TestRebindResets(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (!SetTurns(run, 6) || !PlayAndContinue(hud, "ACT_003") || !hud.LowTurnWarningOpen)
                return false;
            hud.LowTurnWarning.ConfirmButton.onClick.Invoke();
            RunState again;
            if (!RunState.TryStart(database, "SHOP_001", out again))
                return false;
            hud.Bind(database, again, null, new FixedChanceRoll(false), null, null, new FixedIntRoll(0));
            if (hud.LowTurnWarningOpen || !SetTurns(again, 6) || !PlayAndContinue(hud, "ACT_003"))
                return false;
            return hud.LowTurnWarningOpen && again.RemainingTurns == 5;
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool TestEscapeButtonUnchanged(CsvDatabase database)
    {
        V02RunHud hud;
        RunState run;
        if (!TryHud(database, out hud, out run))
            return false;
        try
        {
            if (hud.EscapePrepButton == null)
                return false;
            hud.EscapePrepButton.onClick.Invoke();
            return hud.EscapePrepNoticeOpen
                && !hud.LowTurnWarningOpen
                && run.CurrentPhase == "MOVE"
                && run.RemainingTurns == run.Shop.StartTurn;
        }
        finally
        {
            Object.DestroyImmediate(hud.gameObject);
        }
    }

    static bool PlayAndContinue(V02RunHud hud, string actionId)
    {
        return hud.TryChoose(actionId, false) && hud.TryContinueResult();
    }

    static bool SetTurns(RunState run, int turns)
    {
        int delta = turns - run.RemainingTurns;
        return delta == 0 || run.ApplyTurnDelta(delta);
    }

    static bool TryHud(CsvDatabase database, out V02RunHud hud, out RunState run)
    {
        hud = null;
        run = null;
        V02RunHud prefab = Resources.Load<V02RunHud>(V02RunHud.ResourcePath);
        if (prefab == null || !RunState.TryStart(database, "SHOP_001", out run))
            return false;
        hud = Object.Instantiate(prefab);
        hud.Bind(database, run, null, new FixedChanceRoll(false), null, null, new FixedIntRoll(0));
        return hud.EscapePrepButton != null;
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Candy Thief/V02/Run Low Turn Warning Tests")]
    static void MenuRunAll()
    {
        CsvDatabase database = CsvDatabase.Current;
        if (database == null || !database.Loaded || database.HasErrors)
            database = CsvLoadRunner.LoadAndReport();
        if (database == null || database.HasErrors)
            return;
        RunAll(database);
    }

    public static void RunBatch()
    {
        CsvDatabase database = CsvLoadRunner.LoadAndReport();
        bool passed = database != null && !database.HasErrors && RunAll(database);
        UnityEditor.EditorApplication.Exit(passed ? 0 : 1);
    }
#endif
}
