namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9341 =
    | Foo of Foo9340
    | Bar

[<RequireQualifiedAccess>]
module Foo9341 =
    let foo: Foo9341 = Foo9341.Foo Foo9340.foo

    let tryGetFoo (foo: Foo9341) : Foo9340 option =
        match foo with
        | Foo9341.Foo foo -> Some foo
        | Foo9341.Bar -> None
