// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class CrownControl : ModuleRules
{
	public CrownControl(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
            "NPCSystem"
        });

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"CrownControl",
			"CrownControl/Variant_Platforming",
			"CrownControl/Variant_Platforming/Animation",
			"CrownControl/Variant_Combat",
			"CrownControl/Variant_Combat/AI",
			"CrownControl/Variant_Combat/Animation",
			"CrownControl/Variant_Combat/Gameplay",
			"CrownControl/Variant_Combat/Interfaces",
			"CrownControl/Variant_Combat/UI",
			"CrownControl/Variant_SideScrolling",
			"CrownControl/Variant_SideScrolling/AI",
			"CrownControl/Variant_SideScrolling/Gameplay",
			"CrownControl/Variant_SideScrolling/Interfaces",
			"CrownControl/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
