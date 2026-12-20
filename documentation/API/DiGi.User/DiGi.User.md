#### [DiGi\.User](DiGi.User.Overview.md 'DiGi\.User\.Overview')

## DiGi\.User Namespace
### Classes

<a name='DiGi.User.Create'></a>

## Create Class

Provides static factory methods for the objects of the DiGi user system\.

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.User.Create.AssistantSettingDefinitions()'></a>

## Create\.AssistantSettingDefinitions\(\) Method

Creates the list of assistant setting keys with their defaults and ranges\. The list is code, not data: a new installation behaves exactly as the documents describe, keys are added, never renamed, and no stored row is needed for a limit to have its agreed value\.

The five keys are the assistant limits (24 §2.4): `assistant.messagesPerHour` (60, 1-500), `assistant.messagesPerDay` and `assistant.tokensPerDay` (both 0 until the operator sets them, 0-5,000 and 0-100,000,000), `assistant.ownMessagesPerDay` (200, 0-5,000) and `assistant.maxOwnModels` (10, 1-50). Every call returns a fresh list, so a caller may keep or change what it gets without the next caller noticing.

```csharp
public static System.Collections.Generic.List<DiGi.User.Classes.AssistantSettingDefinition> AssistantSettingDefinitions();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[AssistantSettingDefinition](DiGi.User.Classes.md#DiGi.User.Classes.AssistantSettingDefinition 'DiGi\.User\.Classes\.AssistantSettingDefinition')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The list of the assistant setting keys, in the order the documents list them\.

<a name='DiGi.User.Query'></a>

## Query Class

Provides static extension methods for resolving user permission levels\.

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.User.Query.AssistantAccess(thisSystem.Nullable_int_)'></a>

## Query\.AssistantAccess\(this Nullable\<int\>\) Method

Resolves a stored assistant access value, denying by default: a missing, undefined or unknown value is [Off](DiGi.User.Enums.md#DiGi.User.Enums.AssistantAccess.Off 'DiGi\.User\.Enums\.AssistantAccess\.Off')\.

```csharp
public static DiGi.User.Enums.AssistantAccess AssistantAccess(this System.Nullable<int> value);
```
#### Parameters

<a name='DiGi.User.Query.AssistantAccess(thisSystem.Nullable_int_).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value, or null when there is none\.

#### Returns
[AssistantAccess](DiGi.User.Enums.md#DiGi.User.Enums.AssistantAccess 'DiGi\.User\.Enums\.AssistantAccess')  
[Off](DiGi.User.Enums.md#DiGi.User.Enums.AssistantAccess.Off 'DiGi\.User\.Enums\.AssistantAccess\.Off'), [OwnModels](DiGi.User.Enums.md#DiGi.User.Enums.AssistantAccess.OwnModels 'DiGi\.User\.Enums\.AssistantAccess\.OwnModels') or [AllModels](DiGi.User.Enums.md#DiGi.User.Enums.AssistantAccess.AllModels 'DiGi\.User\.Enums\.AssistantAccess\.AllModels')\.

<a name='DiGi.User.Query.AssistantSettingSource(thisSystem.Nullable_int_)'></a>

## Query\.AssistantSettingSource\(this Nullable\<int\>\) Method

Resolves a stored assistant setting source value, denying by default: a missing, undefined or unknown value is [Undefined](DiGi.User.Enums.md#DiGi.User.Enums.AssistantSettingSource.Undefined 'DiGi\.User\.Enums\.AssistantSettingSource\.Undefined') and counts as no value at that level\.

```csharp
public static DiGi.User.Enums.AssistantSettingSource AssistantSettingSource(this System.Nullable<int> value);
```
#### Parameters

<a name='DiGi.User.Query.AssistantSettingSource(thisSystem.Nullable_int_).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The stored value, or null when there is none\.

#### Returns
[AssistantSettingSource](DiGi.User.Enums.md#DiGi.User.Enums.AssistantSettingSource 'DiGi\.User\.Enums\.AssistantSettingSource')  
[Platform](DiGi.User.Enums.md#DiGi.User.Enums.AssistantSettingSource.Platform 'DiGi\.User\.Enums\.AssistantSettingSource\.Platform'), [Account](DiGi.User.Enums.md#DiGi.User.Enums.AssistantSettingSource.Account 'DiGi\.User\.Enums\.AssistantSettingSource\.Account'), [User](DiGi.User.Enums.md#DiGi.User.Enums.AssistantSettingSource.User 'DiGi\.User\.Enums\.AssistantSettingSource\.User'), or [Undefined](DiGi.User.Enums.md#DiGi.User.Enums.AssistantSettingSource.Undefined 'DiGi\.User\.Enums\.AssistantSettingSource\.Undefined')\.

<a name='DiGi.User.Query.UserLevel(thisint)'></a>

## Query\.UserLevel\(this int\) Method

Resolves an integer level value to the highest matching [UserLevel\(this int\)](DiGi.User.md#DiGi.User.Query.UserLevel(thisint) 'DiGi\.User\.Query\.UserLevel\(this int\)') tier\.

```csharp
public static DiGi.User.Enums.UserLevel UserLevel(this int level);
```
#### Parameters

<a name='DiGi.User.Query.UserLevel(thisint).level'></a>

`level` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The integer permission level to resolve\.

#### Returns
[UserLevel](DiGi.User.Enums.md#DiGi.User.Enums.UserLevel 'DiGi\.User\.Enums\.UserLevel')  
The corresponding [UserLevel\(this int\)](DiGi.User.md#DiGi.User.Query.UserLevel(thisint) 'DiGi\.User\.Query\.UserLevel\(this int\)') enum value\.