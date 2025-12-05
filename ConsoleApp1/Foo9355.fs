namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9355 =
    | Foo of Foo9354
    | Bar

[<RequireQualifiedAccess>]
module Foo9355 =
    let foo: Foo9355 = Foo9355.Foo Foo9354.foo

    let tryGetFoo (foo: Foo9355) : Foo9354 option =
        match foo with
        | Foo9355.Foo foo -> Some foo
        | Foo9355.Bar -> None
