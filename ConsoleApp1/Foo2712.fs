namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2712 =
    | Foo of Foo2711
    | Bar

[<RequireQualifiedAccess>]
module Foo2712 =
    let foo: Foo2712 = Foo2712.Foo Foo2711.foo

    let tryGetFoo (foo: Foo2712) : Foo2711 option =
        match foo with
        | Foo2712.Foo foo -> Some foo
        | Foo2712.Bar -> None
