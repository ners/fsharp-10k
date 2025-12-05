namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9575 =
    | Foo of Foo9574
    | Bar

[<RequireQualifiedAccess>]
module Foo9575 =
    let foo: Foo9575 = Foo9575.Foo Foo9574.foo

    let tryGetFoo (foo: Foo9575) : Foo9574 option =
        match foo with
        | Foo9575.Foo foo -> Some foo
        | Foo9575.Bar -> None
