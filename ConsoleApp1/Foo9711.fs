namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9711 =
    | Foo of Foo9710
    | Bar

[<RequireQualifiedAccess>]
module Foo9711 =
    let foo: Foo9711 = Foo9711.Foo Foo9710.foo

    let tryGetFoo (foo: Foo9711) : Foo9710 option =
        match foo with
        | Foo9711.Foo foo -> Some foo
        | Foo9711.Bar -> None
