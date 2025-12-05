namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9342 =
    | Foo of Foo9341
    | Bar

[<RequireQualifiedAccess>]
module Foo9342 =
    let foo: Foo9342 = Foo9342.Foo Foo9341.foo

    let tryGetFoo (foo: Foo9342) : Foo9341 option =
        match foo with
        | Foo9342.Foo foo -> Some foo
        | Foo9342.Bar -> None
