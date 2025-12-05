namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1554 =
    | Foo of Foo1553
    | Bar

[<RequireQualifiedAccess>]
module Foo1554 =
    let foo: Foo1554 = Foo1554.Foo Foo1553.foo

    let tryGetFoo (foo: Foo1554) : Foo1553 option =
        match foo with
        | Foo1554.Foo foo -> Some foo
        | Foo1554.Bar -> None
