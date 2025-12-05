namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9329 =
    | Foo of Foo9328
    | Bar

[<RequireQualifiedAccess>]
module Foo9329 =
    let foo: Foo9329 = Foo9329.Foo Foo9328.foo

    let tryGetFoo (foo: Foo9329) : Foo9328 option =
        match foo with
        | Foo9329.Foo foo -> Some foo
        | Foo9329.Bar -> None
