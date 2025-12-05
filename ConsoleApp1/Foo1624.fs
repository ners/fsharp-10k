namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1624 =
    | Foo of Foo1623
    | Bar

[<RequireQualifiedAccess>]
module Foo1624 =
    let foo: Foo1624 = Foo1624.Foo Foo1623.foo

    let tryGetFoo (foo: Foo1624) : Foo1623 option =
        match foo with
        | Foo1624.Foo foo -> Some foo
        | Foo1624.Bar -> None
