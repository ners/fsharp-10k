namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9364 =
    | Foo of Foo9363
    | Bar

[<RequireQualifiedAccess>]
module Foo9364 =
    let foo: Foo9364 = Foo9364.Foo Foo9363.foo

    let tryGetFoo (foo: Foo9364) : Foo9363 option =
        match foo with
        | Foo9364.Foo foo -> Some foo
        | Foo9364.Bar -> None
