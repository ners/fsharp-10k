namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1613 =
    | Foo of Foo1612
    | Bar

[<RequireQualifiedAccess>]
module Foo1613 =
    let foo: Foo1613 = Foo1613.Foo Foo1612.foo

    let tryGetFoo (foo: Foo1613) : Foo1612 option =
        match foo with
        | Foo1613.Foo foo -> Some foo
        | Foo1613.Bar -> None
