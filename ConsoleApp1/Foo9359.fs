namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9359 =
    | Foo of Foo9358
    | Bar

[<RequireQualifiedAccess>]
module Foo9359 =
    let foo: Foo9359 = Foo9359.Foo Foo9358.foo

    let tryGetFoo (foo: Foo9359) : Foo9358 option =
        match foo with
        | Foo9359.Foo foo -> Some foo
        | Foo9359.Bar -> None
