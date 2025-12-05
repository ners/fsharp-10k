namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo711 =
    | Foo of Foo710
    | Bar

[<RequireQualifiedAccess>]
module Foo711 =
    let foo: Foo711 = Foo711.Foo Foo710.foo

    let tryGetFoo (foo: Foo711) : Foo710 option =
        match foo with
        | Foo711.Foo foo -> Some foo
        | Foo711.Bar -> None
