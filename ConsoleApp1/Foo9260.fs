namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9260 =
    | Foo of Foo9259
    | Bar

[<RequireQualifiedAccess>]
module Foo9260 =
    let foo: Foo9260 = Foo9260.Foo Foo9259.foo

    let tryGetFoo (foo: Foo9260) : Foo9259 option =
        match foo with
        | Foo9260.Foo foo -> Some foo
        | Foo9260.Bar -> None
