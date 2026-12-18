#### [DiGi\.User](DiGi.User.Overview.md 'DiGi\.User\.Overview')

## DiGi\.User\.Classes Namespace
### Classes

<a name='DiGi.User.Classes.User'></a>

## User Class

Represents a user within the system, providing properties for identity and contact information and supporting serialization\.

```csharp
public class User : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → User
### Constructors

<a name='DiGi.User.Classes.User.User(DiGi.User.Classes.User)'></a>

## User\(User\) Constructor

Initializes a new instance of the User class by copying another User object\.

```csharp
public User(DiGi.User.Classes.User user);
```
#### Parameters

<a name='DiGi.User.Classes.User.User(DiGi.User.Classes.User).user'></a>

`user` [User](DiGi.User.Classes.md#DiGi.User.Classes.User 'DiGi\.User\.Classes\.User')

The source User object to copy from\.

<a name='DiGi.User.Classes.User.User(string)'></a>

## User\(string\) Constructor

Initializes a new instance of the User class with a specified email\.

```csharp
public User(string? email);
```
#### Parameters

<a name='DiGi.User.Classes.User.User(string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user\.

<a name='DiGi.User.Classes.User.User(System.Text.Json.Nodes.JsonObject)'></a>

## User\(JsonObject\) Constructor

Initializes a new instance of the User class from a JsonObject\.

```csharp
public User(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.User.Classes.User.User(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing user data\.
### Properties

<a name='DiGi.User.Classes.User.Email'></a>

## User\.Email Property

Gets or sets the email address of the user\.

```csharp
public string? Email { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.User.FirstName'></a>

## User\.FirstName Property

Gets or sets the first name of the user\.

```csharp
public string? FirstName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.User.LastName'></a>

## User\.LastName Property

Gets or sets the last name of the user\.

```csharp
public string? LastName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.User.Level'></a>

## User\.Level Property

Gets or sets the permission level of the user\.

The value uses a tiered gradient scale with one-order-of-magnitude gaps between tiers
            (Guest = 0, User = 10, Admin = 100, Owner = 1000), so intermediate levels
            can be inserted later without renumbering. Use [GetUserLevel\(\)](DiGi.User.Classes.md#DiGi.User.Classes.User.GetUserLevel() 'DiGi\.User\.Classes\.User\.GetUserLevel\(\)') to resolve the
            integer to its [UserLevel](DiGi.User.Enums.md#DiGi.User.Enums.UserLevel 'DiGi\.User\.Enums\.UserLevel') tier.

```csharp
public int Level { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.User.Classes.User.GetUserLevel()'></a>

## User\.GetUserLevel\(\) Method

Resolves the [Level](DiGi.User.Classes.md#DiGi.User.Classes.User.Level 'DiGi\.User\.Classes\.User\.Level') integer to the highest matching [UserLevel](DiGi.User.Enums.md#DiGi.User.Enums.UserLevel 'DiGi\.User\.Enums\.UserLevel') tier\.

```csharp
public DiGi.User.Enums.UserLevel GetUserLevel();
```

#### Returns
[UserLevel](DiGi.User.Enums.md#DiGi.User.Enums.UserLevel 'DiGi\.User\.Enums\.UserLevel')  
The corresponding [UserLevel](DiGi.User.Enums.md#DiGi.User.Enums.UserLevel 'DiGi\.User\.Enums\.UserLevel') enum value\.

<a name='DiGi.User.Classes.UserAccessToken'></a>

## UserAccessToken Class

Describes one personal access token of a user: a long\-lived, revocable, scope\-limited credential a script or an AI model presents instead of the user's one\-hour session token\.

The secret itself is never part of this object: it is shown once when the token is created and only its SHA-256 hash is stored, beside this description, in the `user_access_tokens` table.

```csharp
public class UserAccessToken : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → UserAccessToken
### Constructors

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(DiGi.User.Classes.UserAccessToken)'></a>

## UserAccessToken\(UserAccessToken\) Constructor

Initializes a new instance of the [UserAccessToken](DiGi.User.Classes.md#DiGi.User.Classes.UserAccessToken 'DiGi\.User\.Classes\.UserAccessToken') class as a copy of another instance\.

```csharp
public UserAccessToken(DiGi.User.Classes.UserAccessToken? userAccessToken);
```
#### Parameters

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(DiGi.User.Classes.UserAccessToken).userAccessToken'></a>

`userAccessToken` [UserAccessToken](DiGi.User.Classes.md#DiGi.User.Classes.UserAccessToken 'DiGi\.User\.Classes\.UserAccessToken')

The token description to copy, or null for an empty instance\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_)'></a>

## UserAccessToken\(Guid, string, string, DateTimeOffset, DateTimeOffset, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [UserAccessToken](DiGi.User.Classes.md#DiGi.User.Classes.UserAccessToken 'DiGi\.User\.Classes\.UserAccessToken') class\.

```csharp
public UserAccessToken(System.Guid id, string? name, string? scope, System.DateTimeOffset createdAt, System.DateTimeOffset expiresAt, System.Nullable<System.DateTimeOffset> revokedAt);
```
#### Parameters

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the token, by which its owner lists and revokes it\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The label the owner gave the token, such as the name of the tool that uses it\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_).scope'></a>

`scope` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The scope the token is limited to; a route accepts the token only for the scope it names\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_).createdAt'></a>

`createdAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When the token was created\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_).expiresAt'></a>

`expiresAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When the token stops being accepted\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Guid,string,string,System.DateTimeOffset,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_).revokedAt'></a>

`revokedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the owner revoked the token, or null while it is not revoked\.

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Text.Json.Nodes.JsonObject)'></a>

## UserAccessToken\(JsonObject\) Constructor

Initializes a new instance of the [UserAccessToken](DiGi.User.Classes.md#DiGi.User.Classes.UserAccessToken 'DiGi\.User\.Classes\.UserAccessToken') class from its JSON representation\.

```csharp
public UserAccessToken(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.User.Classes.UserAccessToken.UserAccessToken(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.User.Classes.UserAccessToken.CreatedAt'></a>

## UserAccessToken\.CreatedAt Property

Gets when the token was created\.

```csharp
public System.DateTimeOffset CreatedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.User.Classes.UserAccessToken.ExpiresAt'></a>

## UserAccessToken\.ExpiresAt Property

Gets when the token stops being accepted\.

```csharp
public System.DateTimeOffset ExpiresAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.User.Classes.UserAccessToken.Id'></a>

## UserAccessToken\.Id Property

Gets the identifier of the token, by which its owner lists and revokes it\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.User.Classes.UserAccessToken.Name'></a>

## UserAccessToken\.Name Property

Gets the label the owner gave the token\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserAccessToken.RevokedAt'></a>

## UserAccessToken\.RevokedAt Property

Gets when the owner revoked the token, or null while it is not revoked\.

```csharp
public System.Nullable<System.DateTimeOffset> RevokedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.Classes.UserAccessToken.Scope'></a>

## UserAccessToken\.Scope Property

Gets the scope the token is limited to\.

```csharp
public string? Scope { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserCredential'></a>

## UserCredential Class

Represents the stored password credential of a user, keyed by the same unique email as the [User](DiGi.User.Classes.md#DiGi.User.Classes.User 'DiGi\.User\.Classes\.User') it belongs to\.

The password itself is never stored. [PasswordHash](DiGi.User.Classes.md#DiGi.User.Classes.UserCredential.PasswordHash 'DiGi\.User\.Classes\.UserCredential\.PasswordHash') holds the Base64 encoded PBKDF2 derived key of the
            password, salted with [PasswordSalt](DiGi.User.Classes.md#DiGi.User.Classes.UserCredential.PasswordSalt 'DiGi\.User\.Classes\.UserCredential\.PasswordSalt') and stretched over [PasswordIterations](DiGi.User.Classes.md#DiGi.User.Classes.UserCredential.PasswordIterations 'DiGi\.User\.Classes\.UserCredential\.PasswordIterations') iterations. The
            iteration count is stored per credential so it can be raised later without invalidating the credentials already written.

This type exists for storage and verification only. It carries the material an offline attack needs and MUST NEVER be
            returned from an endpoint, logged, or embedded in the [User](DiGi.User.Classes.md#DiGi.User.Classes.User 'DiGi\.User\.Classes\.User') payload.

```csharp
public class UserCredential : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → UserCredential
### Constructors

<a name='DiGi.User.Classes.UserCredential.UserCredential(DiGi.User.Classes.UserCredential)'></a>

## UserCredential\(UserCredential\) Constructor

Initializes a new instance of the UserCredential class by copying another UserCredential object\.

```csharp
public UserCredential(DiGi.User.Classes.UserCredential userCredential);
```
#### Parameters

<a name='DiGi.User.Classes.UserCredential.UserCredential(DiGi.User.Classes.UserCredential).userCredential'></a>

`userCredential` [UserCredential](DiGi.User.Classes.md#DiGi.User.Classes.UserCredential 'DiGi\.User\.Classes\.UserCredential')

The source UserCredential object to copy from\.

<a name='DiGi.User.Classes.UserCredential.UserCredential(string,string,string,int)'></a>

## UserCredential\(string, string, string, int\) Constructor

Initializes a new instance of the UserCredential class\.

```csharp
public UserCredential(string? email, string? passwordHash, string? passwordSalt, int passwordIterations);
```
#### Parameters

<a name='DiGi.User.Classes.UserCredential.UserCredential(string,string,string,int).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user the credential belongs to\.

<a name='DiGi.User.Classes.UserCredential.UserCredential(string,string,string,int).passwordHash'></a>

`passwordHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The Base64 encoded PBKDF2 derived key of the password\.

<a name='DiGi.User.Classes.UserCredential.UserCredential(string,string,string,int).passwordSalt'></a>

`passwordSalt` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The Base64 encoded salt the derived key was produced with\.

<a name='DiGi.User.Classes.UserCredential.UserCredential(string,string,string,int).passwordIterations'></a>

`passwordIterations` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of PBKDF2 iterations the derived key was produced with\.

<a name='DiGi.User.Classes.UserCredential.UserCredential(System.Text.Json.Nodes.JsonObject)'></a>

## UserCredential\(JsonObject\) Constructor

Initializes a new instance of the UserCredential class from a JsonObject\.

```csharp
public UserCredential(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.User.Classes.UserCredential.UserCredential(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing user credential data\.
### Properties

<a name='DiGi.User.Classes.UserCredential.Email'></a>

## UserCredential\.Email Property

Gets the email address of the user the credential belongs to\.

```csharp
public string? Email { get; private set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserCredential.PasswordHash'></a>

## UserCredential\.PasswordHash Property

Gets the Base64 encoded PBKDF2 derived key of the password\.

```csharp
public string? PasswordHash { get; private set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserCredential.PasswordIterations'></a>

## UserCredential\.PasswordIterations Property

Gets the number of PBKDF2 iterations the derived key was produced with\.

```csharp
public int PasswordIterations { get; private set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.Classes.UserCredential.PasswordSalt'></a>

## UserCredential\.PasswordSalt Property

Gets the Base64 encoded salt the derived key was produced with\.

```csharp
public string? PasswordSalt { get; private set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserLogin'></a>

## UserLogin Class

Represents the login credentials for a user, providing functionality for serialization and initialization from various sources\.

```csharp
public class UserLogin : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → UserLogin
### Constructors

<a name='DiGi.User.Classes.UserLogin.UserLogin(DiGi.User.Classes.UserLogin)'></a>

## UserLogin\(UserLogin\) Constructor

Initializes a new instance of the UserLogin class by copying another UserLogin object\.

```csharp
public UserLogin(DiGi.User.Classes.UserLogin userLogin);
```
#### Parameters

<a name='DiGi.User.Classes.UserLogin.UserLogin(DiGi.User.Classes.UserLogin).userLogin'></a>

`userLogin` [UserLogin](DiGi.User.Classes.md#DiGi.User.Classes.UserLogin 'DiGi\.User\.Classes\.UserLogin')

The source UserLogin object to copy from\.

<a name='DiGi.User.Classes.UserLogin.UserLogin(string)'></a>

## UserLogin\(string\) Constructor

Initializes a new instance of the UserLogin class with the specified email\.

```csharp
public UserLogin(string? email);
```
#### Parameters

<a name='DiGi.User.Classes.UserLogin.UserLogin(string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user\.

<a name='DiGi.User.Classes.UserLogin.UserLogin(System.Text.Json.Nodes.JsonObject)'></a>

## UserLogin\(JsonObject\) Constructor

Initializes a new instance of the UserLogin class from a JsonObject\.

```csharp
public UserLogin(System.Text.Json.Nodes.JsonObject jsonObject);
```
#### Parameters

<a name='DiGi.User.Classes.UserLogin.UserLogin(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object containing user login data\.
### Properties

<a name='DiGi.User.Classes.UserLogin.Email'></a>

## UserLogin\.Email Property

Gets the email address of the user\.

```csharp
public string? Email { get; private set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserLogin.Password'></a>

## UserLogin\.Password Property

Gets the password of the user\.

```csharp
public string? Password { get; private set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModel'></a>

## UserModel Class

Describes one AI model a user connected for the DiGi assistants: a cloud service with the user's own key, or a model on the user's own computer\.

The key is never part of this object, only its last characters ([KeyHint](DiGi.User.Classes.md#DiGi.User.Classes.UserModel.KeyHint 'DiGi\.User\.Classes\.UserModel\.KeyHint')); the encrypted key is a separate [UserModelKey](DiGi.User.Classes.md#DiGi.User.Classes.UserModelKey 'DiGi\.User\.Classes\.UserModelKey').

```csharp
public class UserModel : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → UserModel
### Constructors

<a name='DiGi.User.Classes.UserModel.UserModel(DiGi.User.Classes.UserModel)'></a>

## UserModel\(UserModel\) Constructor

Initializes a new instance of the [UserModel](DiGi.User.Classes.md#DiGi.User.Classes.UserModel 'DiGi\.User\.Classes\.UserModel') class as a copy of another instance\.

```csharp
public UserModel(DiGi.User.Classes.UserModel? userModel);
```
#### Parameters

<a name='DiGi.User.Classes.UserModel.UserModel(DiGi.User.Classes.UserModel).userModel'></a>

`userModel` [UserModel](DiGi.User.Classes.md#DiGi.User.Classes.UserModel 'DiGi\.User\.Classes\.UserModel')

The instance to copy, or null for an empty instance\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult)'></a>

## UserModel\(Guid, UserModelKind, string, string, string, string, Nullable\<Guid\>, bool, DateTimeOffset, Nullable\<DateTimeOffset\>, Nullable\<DateTimeOffset\>, UserModelTestResult\) Constructor

Initializes a new instance of the [UserModel](DiGi.User.Classes.md#DiGi.User.Classes.UserModel 'DiGi\.User\.Classes\.UserModel') class\.

```csharp
public UserModel(System.Guid id, DiGi.User.Enums.UserModelKind kind, string? name, string? provider, string? model, string? keyHint, System.Nullable<System.Guid> nodeId, bool isDefault, System.DateTimeOffset createdAt, System.Nullable<System.DateTimeOffset> lastUsedAt, System.Nullable<System.DateTimeOffset> testedAt, DiGi.User.Enums.UserModelTestResult testResult);
```
#### Parameters

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\. The web server chooses it, because the encrypted key is bound to it\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).kind'></a>

`kind` [UserModelKind](DiGi.User.Enums.md#DiGi.User.Enums.UserModelKind 'DiGi\.User\.Enums\.UserModelKind')

Where the model runs\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gave the connection, unique within the account\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).provider'></a>

`provider` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the cloud service, or null for a model on the user's own computer\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).model'></a>

`model` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The model, as the service or the local program names it\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).keyHint'></a>

`keyHint` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last characters of the key, or null when there is none\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine the model runs on, or null for a cloud service\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether new chats start with this model\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).createdAt'></a>

`createdAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When the connection was added\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).lastUsedAt'></a>

`lastUsedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the connection was last used, or null\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).testedAt'></a>

`testedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the connection was last tested, or null\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Guid,DiGi.User.Enums.UserModelKind,string,string,string,string,System.Nullable_System.Guid_,bool,System.DateTimeOffset,System.Nullable_System.DateTimeOffset_,System.Nullable_System.DateTimeOffset_,DiGi.User.Enums.UserModelTestResult).testResult'></a>

`testResult` [UserModelTestResult](DiGi.User.Enums.md#DiGi.User.Enums.UserModelTestResult 'DiGi\.User\.Enums\.UserModelTestResult')

The outcome of the last test\.

<a name='DiGi.User.Classes.UserModel.UserModel(System.Text.Json.Nodes.JsonObject)'></a>

## UserModel\(JsonObject\) Constructor

Initializes a new instance of the [UserModel](DiGi.User.Classes.md#DiGi.User.Classes.UserModel 'DiGi\.User\.Classes\.UserModel') class from its JSON representation\.

```csharp
public UserModel(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.User.Classes.UserModel.UserModel(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.User.Classes.UserModel.CreatedAt'></a>

## UserModel\.CreatedAt Property

Gets when the connection was added\.

```csharp
public System.DateTimeOffset CreatedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.User.Classes.UserModel.Id'></a>

## UserModel\.Id Property

Gets the identifier of the connection\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.User.Classes.UserModel.IsDefault'></a>

## UserModel\.IsDefault Property

Gets a value indicating whether new chats start with this model\.

```csharp
public bool IsDefault { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.User.Classes.UserModel.KeyHint'></a>

## UserModel\.KeyHint Property

Gets the last characters of the key, or null when there is none\.

```csharp
public string? KeyHint { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModel.Kind'></a>

## UserModel\.Kind Property

Gets where the model runs\.

```csharp
public DiGi.User.Enums.UserModelKind Kind { get; }
```

#### Property Value
[UserModelKind](DiGi.User.Enums.md#DiGi.User.Enums.UserModelKind 'DiGi\.User\.Enums\.UserModelKind')

<a name='DiGi.User.Classes.UserModel.LastUsedAt'></a>

## UserModel\.LastUsedAt Property

Gets when the connection was last used, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> LastUsedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.Classes.UserModel.Model'></a>

## UserModel\.Model Property

Gets the model, as the service or the local program names it\.

```csharp
public string? Model { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModel.Name'></a>

## UserModel\.Name Property

Gets the name the user gave the connection\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModel.NodeId'></a>

## UserModel\.NodeId Property

Gets the machine the model runs on, or null for a cloud service\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.Classes.UserModel.Provider'></a>

## UserModel\.Provider Property

Gets the name of the cloud service, or null for a model on the user's own computer\.

```csharp
public string? Provider { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModel.TestedAt'></a>

## UserModel\.TestedAt Property

Gets when the connection was last tested, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> TestedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.User.Classes.UserModel.TestResult'></a>

## UserModel\.TestResult Property

Gets the outcome of the last test\.

```csharp
public DiGi.User.Enums.UserModelTestResult TestResult { get; }
```

#### Property Value
[UserModelTestResult](DiGi.User.Enums.md#DiGi.User.Enums.UserModelTestResult 'DiGi\.User\.Enums\.UserModelTestResult')

<a name='DiGi.User.Classes.UserModelKey'></a>

## UserModelKey Class

The API key of an AI model connected by a user \([UserModel](DiGi.User.Classes.md#DiGi.User.Classes.UserModel 'DiGi\.User\.Classes\.UserModel')\), encrypted by the web server\.

Only the web server holds the secret that opens it. The user service stores and returns these values without being able to read the key. The key is bound to its account, connection and service, so it does not open in another row.

```csharp
public class UserModelKey : DiGi.Core.Classes.SerializableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → UserModelKey
### Constructors

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(DiGi.User.Classes.UserModelKey)'></a>

## UserModelKey\(UserModelKey\) Constructor

Initializes a new instance of the [UserModelKey](DiGi.User.Classes.md#DiGi.User.Classes.UserModelKey 'DiGi\.User\.Classes\.UserModelKey') class as a copy of another instance\.

```csharp
public UserModelKey(DiGi.User.Classes.UserModelKey? userModelKey);
```
#### Parameters

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(DiGi.User.Classes.UserModelKey).userModelKey'></a>

`userModelKey` [UserModelKey](DiGi.User.Classes.md#DiGi.User.Classes.UserModelKey 'DiGi\.User\.Classes\.UserModelKey')

The instance to copy, or null for an empty instance\.

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(string,string,int)'></a>

## UserModelKey\(string, string, int\) Constructor

Initializes a new instance of the [UserModelKey](DiGi.User.Classes.md#DiGi.User.Classes.UserModelKey 'DiGi\.User\.Classes\.UserModelKey') class\.

```csharp
public UserModelKey(string? encrypted, string? nonce, int version);
```
#### Parameters

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(string,string,int).encrypted'></a>

`encrypted` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The AES\-256\-GCM ciphertext followed by its 16\-byte tag, as Base64\.

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(string,string,int).nonce'></a>

`nonce` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The 12\-byte nonce of the encryption, as Base64\.

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(string,string,int).version'></a>

`version` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the web server's secret the key was encrypted with\.

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(System.Text.Json.Nodes.JsonObject)'></a>

## UserModelKey\(JsonObject\) Constructor

Initializes a new instance of the [UserModelKey](DiGi.User.Classes.md#DiGi.User.Classes.UserModelKey 'DiGi\.User\.Classes\.UserModelKey') class from its JSON representation\.

```csharp
public UserModelKey(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.User.Classes.UserModelKey.UserModelKey(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.User.Classes.UserModelKey.Encrypted'></a>

## UserModelKey\.Encrypted Property

Gets the AES\-256\-GCM ciphertext followed by its 16\-byte tag, as Base64\.

```csharp
public string? Encrypted { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModelKey.Nonce'></a>

## UserModelKey\.Nonce Property

Gets the 12\-byte nonce of the encryption, as Base64\.

```csharp
public string? Nonce { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.Classes.UserModelKey.Version'></a>

## UserModelKey\.Version Property

Gets the number of the web server's secret the key was encrypted with\.

```csharp
public int Version { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')