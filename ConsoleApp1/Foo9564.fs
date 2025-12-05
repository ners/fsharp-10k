namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9564 =
    | Foo of Foo9563
    | Bar

[<RequireQualifiedAccess>]
module Foo9564 =
    let foo: Foo9564 = Foo9564.Foo Foo9563.foo

    let tryGetFoo (foo: Foo9564) : Foo9563 option =
        match foo with
        | Foo9564.Foo foo -> Some foo
        | Foo9564.Bar -> None
