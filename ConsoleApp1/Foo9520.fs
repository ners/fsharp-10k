namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9520 =
    | Foo of Foo9519
    | Bar

[<RequireQualifiedAccess>]
module Foo9520 =
    let foo: Foo9520 = Foo9520.Foo Foo9519.foo

    let tryGetFoo (foo: Foo9520) : Foo9519 option =
        match foo with
        | Foo9520.Foo foo -> Some foo
        | Foo9520.Bar -> None
