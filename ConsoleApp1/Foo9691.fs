namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9691 =
    | Foo of Foo9690
    | Bar

[<RequireQualifiedAccess>]
module Foo9691 =
    let foo: Foo9691 = Foo9691.Foo Foo9690.foo

    let tryGetFoo (foo: Foo9691) : Foo9690 option =
        match foo with
        | Foo9691.Foo foo -> Some foo
        | Foo9691.Bar -> None
