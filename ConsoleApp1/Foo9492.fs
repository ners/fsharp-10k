namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9492 =
    | Foo of Foo9491
    | Bar

[<RequireQualifiedAccess>]
module Foo9492 =
    let foo: Foo9492 = Foo9492.Foo Foo9491.foo

    let tryGetFoo (foo: Foo9492) : Foo9491 option =
        match foo with
        | Foo9492.Foo foo -> Some foo
        | Foo9492.Bar -> None
