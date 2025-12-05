namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1550 =
    | Foo of Foo1549
    | Bar

[<RequireQualifiedAccess>]
module Foo1550 =
    let foo: Foo1550 = Foo1550.Foo Foo1549.foo

    let tryGetFoo (foo: Foo1550) : Foo1549 option =
        match foo with
        | Foo1550.Foo foo -> Some foo
        | Foo1550.Bar -> None
