namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6711 =
    | Foo of Foo6710
    | Bar

[<RequireQualifiedAccess>]
module Foo6711 =
    let foo: Foo6711 = Foo6711.Foo Foo6710.foo

    let tryGetFoo (foo: Foo6711) : Foo6710 option =
        match foo with
        | Foo6711.Foo foo -> Some foo
        | Foo6711.Bar -> None
