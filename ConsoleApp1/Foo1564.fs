namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1564 =
    | Foo of Foo1563
    | Bar

[<RequireQualifiedAccess>]
module Foo1564 =
    let foo: Foo1564 = Foo1564.Foo Foo1563.foo

    let tryGetFoo (foo: Foo1564) : Foo1563 option =
        match foo with
        | Foo1564.Foo foo -> Some foo
        | Foo1564.Bar -> None
