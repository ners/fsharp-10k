namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1644 =
    | Foo of Foo1643
    | Bar

[<RequireQualifiedAccess>]
module Foo1644 =
    let foo: Foo1644 = Foo1644.Foo Foo1643.foo

    let tryGetFoo (foo: Foo1644) : Foo1643 option =
        match foo with
        | Foo1644.Foo foo -> Some foo
        | Foo1644.Bar -> None
