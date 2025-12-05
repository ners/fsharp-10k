namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9920 =
    | Foo of Foo9919
    | Bar

[<RequireQualifiedAccess>]
module Foo9920 =
    let foo: Foo9920 = Foo9920.Foo Foo9919.foo

    let tryGetFoo (foo: Foo9920) : Foo9919 option =
        match foo with
        | Foo9920.Foo foo -> Some foo
        | Foo9920.Bar -> None
