namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9485 =
    | Foo of Foo9484
    | Bar

[<RequireQualifiedAccess>]
module Foo9485 =
    let foo: Foo9485 = Foo9485.Foo Foo9484.foo

    let tryGetFoo (foo: Foo9485) : Foo9484 option =
        match foo with
        | Foo9485.Foo foo -> Some foo
        | Foo9485.Bar -> None
