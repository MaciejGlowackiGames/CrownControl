// Copyright (c) 2026 Maciej Głowacki. All Rights Reserved.

using UnrealBuildTool;

public class NPCSystem : ModuleRules
{
    public NPCSystem(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new string[]
            {
                "Core",
                "CoreUObject",
                "Engine",
                "AIModule",
                "NavigationSystem"
            }
        );

        PrivateDependencyModuleNames.AddRange(
            new string[] 
            {
            }
        );
	}
}
