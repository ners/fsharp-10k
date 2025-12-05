namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1658 =
    | Foo of Foo1657
    | Bar

[<RequireQualifiedAccess>]
module Foo1658 =
    let foo: Foo1658 = Foo1658.Foo Foo1657.foo

    let tryGetFoo (foo: Foo1658) : Foo1657 option =
        match foo with
        | Foo1658.Foo foo -> Some foo
        | Foo1658.Bar -> None
