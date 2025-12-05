namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1640 =
    | Foo of Foo1639
    | Bar

[<RequireQualifiedAccess>]
module Foo1640 =
    let foo: Foo1640 = Foo1640.Foo Foo1639.foo

    let tryGetFoo (foo: Foo1640) : Foo1639 option =
        match foo with
        | Foo1640.Foo foo -> Some foo
        | Foo1640.Bar -> None
