namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9449 =
    | Foo of Foo9448
    | Bar

[<RequireQualifiedAccess>]
module Foo9449 =
    let foo: Foo9449 = Foo9449.Foo Foo9448.foo

    let tryGetFoo (foo: Foo9449) : Foo9448 option =
        match foo with
        | Foo9449.Foo foo -> Some foo
        | Foo9449.Bar -> None
