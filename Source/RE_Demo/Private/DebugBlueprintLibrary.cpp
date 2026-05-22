// Fill out your copyright notice in the Description page of Project Settings.


#include "DebugBlueprintLibrary.h"
#include "Engine/Engine.h"

void UDebugBlueprintLibrary::PrintScreenFixed(int32 Key, const FString& Message, FLinearColor Color, float Duration)
{
	if (GEngine)
	{
		GEngine->AddOnScreenDebugMessage(
			Key,Duration,Color.ToFColor(true),Message);
	}
}
