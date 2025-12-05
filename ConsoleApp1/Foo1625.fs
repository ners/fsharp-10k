namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1625 =
    | Foo of Foo1624
    | Bar

[<RequireQualifiedAccess>]
module Foo1625 =
    let foo: Foo1625 = Foo1625.Foo Foo1624.foo

    let tryGetFoo (foo: Foo1625) : Foo1624 option =
        match foo with
        | Foo1625.Foo foo -> Some foo
        | Foo1625.Bar -> None
