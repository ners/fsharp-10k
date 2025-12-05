namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1591 =
    | Foo of Foo1590
    | Bar

[<RequireQualifiedAccess>]
module Foo1591 =
    let foo: Foo1591 = Foo1591.Foo Foo1590.foo

    let tryGetFoo (foo: Foo1591) : Foo1590 option =
        match foo with
        | Foo1591.Foo foo -> Some foo
        | Foo1591.Bar -> None
