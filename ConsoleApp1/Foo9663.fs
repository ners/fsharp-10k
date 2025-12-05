namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9663 =
    | Foo of Foo9662
    | Bar

[<RequireQualifiedAccess>]
module Foo9663 =
    let foo: Foo9663 = Foo9663.Foo Foo9662.foo

    let tryGetFoo (foo: Foo9663) : Foo9662 option =
        match foo with
        | Foo9663.Foo foo -> Some foo
        | Foo9663.Bar -> None
