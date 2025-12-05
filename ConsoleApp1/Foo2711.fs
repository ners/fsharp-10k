namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2711 =
    | Foo of Foo2710
    | Bar

[<RequireQualifiedAccess>]
module Foo2711 =
    let foo: Foo2711 = Foo2711.Foo Foo2710.foo

    let tryGetFoo (foo: Foo2711) : Foo2710 option =
        match foo with
        | Foo2711.Foo foo -> Some foo
        | Foo2711.Bar -> None
