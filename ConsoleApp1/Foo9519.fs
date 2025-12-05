namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9519 =
    | Foo of Foo9518
    | Bar

[<RequireQualifiedAccess>]
module Foo9519 =
    let foo: Foo9519 = Foo9519.Foo Foo9518.foo

    let tryGetFoo (foo: Foo9519) : Foo9518 option =
        match foo with
        | Foo9519.Foo foo -> Some foo
        | Foo9519.Bar -> None
