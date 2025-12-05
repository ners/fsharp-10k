namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9710 =
    | Foo of Foo9709
    | Bar

[<RequireQualifiedAccess>]
module Foo9710 =
    let foo: Foo9710 = Foo9710.Foo Foo9709.foo

    let tryGetFoo (foo: Foo9710) : Foo9709 option =
        match foo with
        | Foo9710.Foo foo -> Some foo
        | Foo9710.Bar -> None
