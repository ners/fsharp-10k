namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1646 =
    | Foo of Foo1645
    | Bar

[<RequireQualifiedAccess>]
module Foo1646 =
    let foo: Foo1646 = Foo1646.Foo Foo1645.foo

    let tryGetFoo (foo: Foo1646) : Foo1645 option =
        match foo with
        | Foo1646.Foo foo -> Some foo
        | Foo1646.Bar -> None
