namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9563 =
    | Foo of Foo9562
    | Bar

[<RequireQualifiedAccess>]
module Foo9563 =
    let foo: Foo9563 = Foo9563.Foo Foo9562.foo

    let tryGetFoo (foo: Foo9563) : Foo9562 option =
        match foo with
        | Foo9563.Foo foo -> Some foo
        | Foo9563.Bar -> None
