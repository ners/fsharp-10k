namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9284 =
    | Foo of Foo9283
    | Bar

[<RequireQualifiedAccess>]
module Foo9284 =
    let foo: Foo9284 = Foo9284.Foo Foo9283.foo

    let tryGetFoo (foo: Foo9284) : Foo9283 option =
        match foo with
        | Foo9284.Foo foo -> Some foo
        | Foo9284.Bar -> None
