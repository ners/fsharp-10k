namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9486 =
    | Foo of Foo9485
    | Bar

[<RequireQualifiedAccess>]
module Foo9486 =
    let foo: Foo9486 = Foo9486.Foo Foo9485.foo

    let tryGetFoo (foo: Foo9486) : Foo9485 option =
        match foo with
        | Foo9486.Foo foo -> Some foo
        | Foo9486.Bar -> None
