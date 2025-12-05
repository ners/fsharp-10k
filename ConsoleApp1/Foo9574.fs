namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9574 =
    | Foo of Foo9573
    | Bar

[<RequireQualifiedAccess>]
module Foo9574 =
    let foo: Foo9574 = Foo9574.Foo Foo9573.foo

    let tryGetFoo (foo: Foo9574) : Foo9573 option =
        match foo with
        | Foo9574.Foo foo -> Some foo
        | Foo9574.Bar -> None
