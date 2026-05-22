// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "Kismet/BlueprintFunctionLibrary.h"
#include "DebugBlueprintLibrary.generated.h"

/**
 * 
 */
UCLASS()
class RE_DEMO_API UDebugBlueprintLibrary : public UBlueprintFunctionLibrary
{
	GENERATED_BODY()
public:
	UFUNCTION(BlueprintCallable,Category="Debug")
	static void PrintScreenFixed(int32 Key,const FString& Message,FLinearColor Color,float Duration );
};
