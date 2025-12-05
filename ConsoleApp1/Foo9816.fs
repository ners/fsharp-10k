namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9816 =
    | Foo of Foo9815
    | Bar

[<RequireQualifiedAccess>]
module Foo9816 =
    let foo: Foo9816 = Foo9816.Foo Foo9815.foo

    let tryGetFoo (foo: Foo9816) : Foo9815 option =
        match foo with
        | Foo9816.Foo foo -> Some foo
        | Foo9816.Bar -> None
