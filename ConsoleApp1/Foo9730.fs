namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9730 =
    | Foo of Foo9729
    | Bar

[<RequireQualifiedAccess>]
module Foo9730 =
    let foo: Foo9730 = Foo9730.Foo Foo9729.foo

    let tryGetFoo (foo: Foo9730) : Foo9729 option =
        match foo with
        | Foo9730.Foo foo -> Some foo
        | Foo9730.Bar -> None
