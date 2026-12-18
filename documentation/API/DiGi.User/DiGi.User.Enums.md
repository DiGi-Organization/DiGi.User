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