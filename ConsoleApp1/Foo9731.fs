namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9731 =
    | Foo of Foo9730
    | Bar

[<RequireQualifiedAccess>]
module Foo9731 =
    let foo: Foo9731 = Foo9731.Foo Foo9730.foo

    let tryGetFoo (foo: Foo9731) : Foo9730 option =
        match foo with
        | Foo9731.Foo foo -> Some foo
        | Foo9731.Bar -> None
