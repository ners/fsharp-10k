namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1711 =
    | Foo of Foo1710
    | Bar

[<RequireQualifiedAccess>]
module Foo1711 =
    let foo: Foo1711 = Foo1711.Foo Foo1710.foo

    let tryGetFoo (foo: Foo1711) : Foo1710 option =
        match foo with
        | Foo1711.Foo foo -> Some foo
        | Foo1711.Bar -> None
