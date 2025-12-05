namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9330 =
    | Foo of Foo9329
    | Bar

[<RequireQualifiedAccess>]
module Foo9330 =
    let foo: Foo9330 = Foo9330.Foo Foo9329.foo

    let tryGetFoo (foo: Foo9330) : Foo9329 option =
        match foo with
        | Foo9330.Foo foo -> Some foo
        | Foo9330.Bar -> None
