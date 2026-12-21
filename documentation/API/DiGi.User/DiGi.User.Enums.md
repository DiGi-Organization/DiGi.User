#### [DiGi\.User](DiGi.User.Overview.md 'DiGi\.User\.Overview')

## DiGi\.User\.Enums Namespace
### Enums

<a name='DiGi.User.Enums.AssistantAccess'></a>

## AssistantAccess Enum

Which AI models the DiGi assistants may answer an account with\. Stored as a number in `users.assistant_access`, so values are added, never renumbered\.

```csharp
public enum AssistantAccess
```
### Fields

<a name='DiGi.User.Enums.AssistantAccess.Undefined'></a>

`Undefined` 0

No readable value; treated as [Off](DiGi.User.Enums.md#DiGi.User.Enums.AssistantAccess.Off 'DiGi\.User\.Enums\.AssistantAccess\.Off')\.

<a name='DiGi.User.Enums.AssistantAccess.Off'></a>

`Off` 1

The account has no assistant\. The value of every new account\.

<a name='DiGi.User.Enums.AssistantAccess.OwnModels'></a>

`OwnModels` 2

Only models the user connected and pays for \([UserModel](DiGi.User.Classes.md#DiGi.User.Classes.UserModel 'DiGi\.User\.Classes\.UserModel')\)\.

<a name='DiGi.User.Enums.AssistantAccess.AllModels'></a>

`AllModels` 3

Also the models the operator pays for\.

<a name='DiGi.User.Enums.AssistantSettingChange'></a>

## AssistantSettingChange Enum

The outcome of writing or resetting an assistant setting value\.

```csharp
public enum AssistantSettingChange
```
### Fields

<a name='DiGi.User.Enums.AssistantSettingChange.Undefined'></a>

`Undefined` 0

Nothing was attempted, because an argument was missing or does not belong together: a source that is not one of the three levels, a value for everybody with an account, or a value for one account without it\.

<a name='DiGi.User.Enums.AssistantSettingChange.Done'></a>

`Done` 1

The value was stored, or the reset left the level without a value \- including when it already had none\.

<a name='DiGi.User.Enums.AssistantSettingChange.NotFound'></a>

`NotFound` 2

The account does not exist, so no value can be stored for it\.

<a name='DiGi.User.Enums.AssistantSettingChange.UnknownKey'></a>

`UnknownKey` 3

There is no such key in the list of assistant settings; the value is outside nothing, because the key defines no range\.

<a name='DiGi.User.Enums.AssistantSettingChange.OutOfRange'></a>

`OutOfRange` 4

The value is outside the range of the key\. The range itself is in [AssistantSettingDefinition](DiGi.User.Classes.md#DiGi.User.Classes.AssistantSettingDefinition 'DiGi\.User\.Classes\.AssistantSettingDefinition'), so the caller can name it in the refusal\.

<a name='DiGi.User.Enums.AssistantSettingChange.AboveAllowed'></a>

`AboveAllowed` 5

The account's own value would be looser than the allowed one, so this one is refused rather than stored\. An own value may be stricter than the allowed one or equal to it as typed, but never looser\.

<a name='DiGi.User.Enums.AssistantSettingSource'></a>

## AssistantSettingSource Enum

Who an assistant setting value is for: the value for everybody, the Superuser's value for one account, or the account's own value\. Stored as a number in `assistant_setting.source`, so values are added, never renumbered; `Organization = 4` arrives with the organizations track\.

```csharp
public enum AssistantSettingSource
```
### Fields

<a name='DiGi.User.Enums.AssistantSettingSource.Undefined'></a>

`Undefined` 0

No readable value\. Never stored: a stored value nobody knows reads as this and counts as no value at that level\.

<a name='DiGi.User.Enums.AssistantSettingSource.Platform'></a>

`Platform` 1

The value for everybody, set by the operator \(`Platform`, `user_id` NULL\)\.

<a name='DiGi.User.Enums.AssistantSettingSource.Account'></a>

`Account` 2

The operator's value for one account \(`Account`\), which stands in place of the value for everybody\.

<a name='DiGi.User.Enums.AssistantSettingSource.User'></a>

`User` 3

The account's own value \(`User`\), kept as typed and never looser than the allowed one: a stricter value counts over it, an equal one changes nothing, and a looser one is refused\.

<a name='DiGi.User.Enums.UserLevel'></a>

## UserLevel Enum

Represents the permission levels for user access control\.
Higher values grant more privileges\. Gaps between values allow intermediate levels to be inserted without renumbering\.

```csharp
public enum UserLevel
```
### Fields

<a name='DiGi.User.Enums.UserLevel.Guest'></a>

`Guest` 0

Guest — no account, zero access\.

<a name='DiGi.User.Enums.UserLevel.User'></a>

`User` 10

User — authenticated, standard features\.

<a name='DiGi.User.Enums.UserLevel.Admin'></a>

`Admin` 100

Admin — manage users, edit configuration, moderate content\.

<a name='DiGi.User.Enums.UserLevel.Owner'></a>

`Owner` 1000

Owner — full system control, destructive or irreversible operations\.

<a name='DiGi.User.Enums.UserModelChange'></a>

## UserModelChange Enum

The outcome of adding or changing an AI model connected by a user\.

```csharp
public enum UserModelChange
```
### Fields

<a name='DiGi.User.Enums.UserModelChange.Undefined'></a>

`Undefined` 0

Nothing was attempted, because an argument was missing\.

<a name='DiGi.User.Enums.UserModelChange.Done'></a>

`Done` 1

The change was stored\.

<a name='DiGi.User.Enums.UserModelChange.NotFound'></a>

`NotFound` 2

The account, or a connection of this account with that identifier, does not exist\.

<a name='DiGi.User.Enums.UserModelChange.NameTaken'></a>

`NameTaken` 3

The account already has a connection with that name\.

<a name='DiGi.User.Enums.UserModelChange.LimitReached'></a>

`LimitReached` 4

The account already has the maximum number of connections\.

<a name='DiGi.User.Enums.UserModelChange.IdentifierTaken'></a>

`IdentifierTaken` 5

The identifier is already in use\.

<a name='DiGi.User.Enums.UserModelChange.KeyVersionNotHigher'></a>

`KeyVersionNotHigher` 6

The key was not encrypted with a newer secret than the stored one, so nothing was changed\.

<a name='DiGi.User.Enums.UserModelKind'></a>

## UserModelKind Enum

Where an AI model connected by a user runs\. Stored as a number in `user_model.kind`, so values are added, never renumbered\.

```csharp
public enum UserModelKind
```
### Fields

<a name='DiGi.User.Enums.UserModelKind.Undefined'></a>

`Undefined` 0

Not set\.

<a name='DiGi.User.Enums.UserModelKind.Cloud'></a>

`Cloud` 1

A cloud service, called with the user's own key\.

<a name='DiGi.User.Enums.UserModelKind.OwnComputer'></a>

`OwnComputer` 2

A model program on the user's own computer, reached through DiGi Node\.

<a name='DiGi.User.Enums.UserModelTestResult'></a>

## UserModelTestResult Enum

The outcome of the last test of an AI model connected by a user\. Stored as a number in `user_model.test_result`, so values are added, never renumbered\.

```csharp
public enum UserModelTestResult
```
### Fields

<a name='DiGi.User.Enums.UserModelTestResult.Undefined'></a>

`Undefined` 0

Not tested yet\.

<a name='DiGi.User.Enums.UserModelTestResult.Works'></a>

`Works` 1

The model answers and can use tools\.

<a name='DiGi.User.Enums.UserModelTestResult.ChatOnly'></a>

`ChatOnly` 2

The model answers but cannot use tools\.

<a name='DiGi.User.Enums.UserModelTestResult.ContextTooSmall'></a>

`ContextTooSmall` 3

The assistant's instructions do not fit the model's context\.

<a name='DiGi.User.Enums.UserModelTestResult.KeyRefused'></a>

`KeyRefused` 4

The service refused the key\.

<a name='DiGi.User.Enums.UserModelTestResult.NoAnswer'></a>

`NoAnswer` 5

The model gave no answer\.