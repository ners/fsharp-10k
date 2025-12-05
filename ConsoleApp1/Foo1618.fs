namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1618 =
    | Foo of Foo1617
    | Bar

[<RequireQualifiedAccess>]
module Foo1618 =
    let foo: Foo1618 = Foo1618.Foo Foo1617.foo

    let tryGetFoo (foo: Foo1618) : Foo1617 option =
        match foo with
        | Foo1618.Foo foo -> Some foo
        | Foo1618.Bar -> None
