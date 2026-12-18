#### [DiGi\.User](DiGi.User.Overview.md 'DiGi\.User\.Overview')

## DiGi\.User Namespace
### Classes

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