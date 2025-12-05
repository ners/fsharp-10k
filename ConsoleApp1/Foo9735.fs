namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9735 =
    | Foo of Foo9734
    | Bar

[<RequireQualifiedAccess>]
module Foo9735 =
    let foo: Foo9735 = Foo9735.Foo Foo9734.foo

    let tryGetFoo (foo: Foo9735) : Foo9734 option =
        match foo with
        | Foo9735.Foo foo -> Some foo
        | Foo9735.Bar -> None
