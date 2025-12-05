namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2518 =
    | Foo of Foo2517
    | Bar

[<RequireQualifiedAccess>]
module Foo2518 =
    let foo: Foo2518 = Foo2518.Foo Foo2517.foo

    let tryGetFoo (foo: Foo2518) : Foo2517 option =
        match foo with
        | Foo2518.Foo foo -> Some foo
        | Foo2518.Bar -> None
