namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo994 =
    | Foo of Foo993
    | Bar

[<RequireQualifiedAccess>]
module Foo994 =
    let foo: Foo994 = Foo994.Foo Foo993.foo

    let tryGetFoo (foo: Foo994) : Foo993 option =
        match foo with
        | Foo994.Foo foo -> Some foo
        | Foo994.Bar -> None
