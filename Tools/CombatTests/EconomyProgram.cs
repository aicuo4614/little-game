static class EconomyProgram
{
    static void Main(string[] args)
    {
        if (args.Contains("--skill-bindings")) { SkillBindingTests.Run(); return; }
        if (args.Contains("--skill-points")) { SkillPointTests.Run(); return; }
        if (args.Contains("--navigation")) { NavigationTests.Run(); return; }
        if (args.Contains("--heap")) { NavigationTests.HeapInvariant(); return; }
        if (args.Contains("--movement")) { MovementTests.Run(); return; }
        RecruitmentTests.Run();
    }
}
