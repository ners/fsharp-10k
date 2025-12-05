namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1563 =
    | Foo of Foo1562
    | Bar

[<RequireQualifiedAccess>]
module Foo1563 =
    let foo: Foo1563 = Foo1563.Foo Foo1562.foo

    let tryGetFoo (foo: Foo1563) : Foo1562 option =
        match foo with
        | Foo1563.Foo foo -> Some foo
        | Foo1563.Bar -> None
