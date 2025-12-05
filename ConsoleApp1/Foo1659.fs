namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1659 =
    | Foo of Foo1658
    | Bar

[<RequireQualifiedAccess>]
module Foo1659 =
    let foo: Foo1659 = Foo1659.Foo Foo1658.foo

    let tryGetFoo (foo: Foo1659) : Foo1658 option =
        match foo with
        | Foo1659.Foo foo -> Some foo
        | Foo1659.Bar -> None
