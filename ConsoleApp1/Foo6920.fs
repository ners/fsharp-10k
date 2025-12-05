namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6920 =
    | Foo of Foo6919
    | Bar

[<RequireQualifiedAccess>]
module Foo6920 =
    let foo: Foo6920 = Foo6920.Foo Foo6919.foo

    let tryGetFoo (foo: Foo6920) : Foo6919 option =
        match foo with
        | Foo6920.Foo foo -> Some foo
        | Foo6920.Bar -> None
