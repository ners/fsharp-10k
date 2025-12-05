namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1619 =
    | Foo of Foo1618
    | Bar

[<RequireQualifiedAccess>]
module Foo1619 =
    let foo: Foo1619 = Foo1619.Foo Foo1618.foo

    let tryGetFoo (foo: Foo1619) : Foo1618 option =
        match foo with
        | Foo1619.Foo foo -> Some foo
        | Foo1619.Bar -> None
