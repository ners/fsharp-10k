namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9450 =
    | Foo of Foo9449
    | Bar

[<RequireQualifiedAccess>]
module Foo9450 =
    let foo: Foo9450 = Foo9450.Foo Foo9449.foo

    let tryGetFoo (foo: Foo9450) : Foo9449 option =
        match foo with
        | Foo9450.Foo foo -> Some foo
        | Foo9450.Bar -> None
