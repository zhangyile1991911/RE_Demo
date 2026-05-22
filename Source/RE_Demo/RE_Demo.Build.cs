// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class RE_Demo : ModuleRules
{
	public RE_Demo(ReadOnlyTargetRules Target) : base(Target)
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
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"RE_Demo",
			"RE_Demo/Variant_Platforming",
			"RE_Demo/Variant_Platforming/Animation",
			"RE_Demo/Variant_Combat",
			"RE_Demo/Variant_Combat/AI",
			"RE_Demo/Variant_Combat/Animation",
			"RE_Demo/Variant_Combat/Gameplay",
			"RE_Demo/Variant_Combat/Interfaces",
			"RE_Demo/Variant_Combat/UI",
			"RE_Demo/Variant_SideScrolling",
			"RE_Demo/Variant_SideScrolling/AI",
			"RE_Demo/Variant_SideScrolling/Gameplay",
			"RE_Demo/Variant_SideScrolling/Interfaces",
			"RE_Demo/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
