namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9503 =
    | Foo of Foo9502
    | Bar

[<RequireQualifiedAccess>]
module Foo9503 =
    let foo: Foo9503 = Foo9503.Foo Foo9502.foo

    let tryGetFoo (foo: Foo9503) : Foo9502 option =
        match foo with
        | Foo9503.Foo foo -> Some foo
        | Foo9503.Bar -> None
