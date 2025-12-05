namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1637 =
    | Foo of Foo1636
    | Bar

[<RequireQualifiedAccess>]
module Foo1637 =
    let foo: Foo1637 = Foo1637.Foo Foo1636.foo

    let tryGetFoo (foo: Foo1637) : Foo1636 option =
        match foo with
        | Foo1637.Foo foo -> Some foo
        | Foo1637.Bar -> None
