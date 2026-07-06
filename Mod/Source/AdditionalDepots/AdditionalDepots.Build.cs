using UnrealBuildTool;

public class AdditionalDepots : ModuleRules
{
	public AdditionalDepots(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
		CppStandard = CppStandardVersion.Cpp20;
		bUseUnity = false;
		OptimizeCode = CodeOptimization.InShippingBuildsOnly;

        PublicDependencyModuleNames.AddRange(["Core", "CoreUObject", "Engine", "GameplayTags", "FactoryGame", "ReliableMessaging", "SML"]);
	}
}
