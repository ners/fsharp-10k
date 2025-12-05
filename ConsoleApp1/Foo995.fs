namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo995 =
    | Foo of Foo994
    | Bar

[<RequireQualifiedAccess>]
module Foo995 =
    let foo: Foo995 = Foo995.Foo Foo994.foo

    let tryGetFoo (foo: Foo995) : Foo994 option =
        match foo with
        | Foo995.Foo foo -> Some foo
        | Foo995.Bar -> None
