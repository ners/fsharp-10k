namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9518 =
    | Foo of Foo9517
    | Bar

[<RequireQualifiedAccess>]
module Foo9518 =
    let foo: Foo9518 = Foo9518.Foo Foo9517.foo

    let tryGetFoo (foo: Foo9518) : Foo9517 option =
        match foo with
        | Foo9518.Foo foo -> Some foo
        | Foo9518.Bar -> None
