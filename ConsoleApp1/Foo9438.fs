namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9438 =
    | Foo of Foo9437
    | Bar

[<RequireQualifiedAccess>]
module Foo9438 =
    let foo: Foo9438 = Foo9438.Foo Foo9437.foo

    let tryGetFoo (foo: Foo9438) : Foo9437 option =
        match foo with
        | Foo9438.Foo foo -> Some foo
        | Foo9438.Bar -> None
