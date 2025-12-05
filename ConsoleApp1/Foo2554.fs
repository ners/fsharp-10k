namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2554 =
    | Foo of Foo2553
    | Bar

[<RequireQualifiedAccess>]
module Foo2554 =
    let foo: Foo2554 = Foo2554.Foo Foo2553.foo

    let tryGetFoo (foo: Foo2554) : Foo2553 option =
        match foo with
        | Foo2554.Foo foo -> Some foo
        | Foo2554.Bar -> None
