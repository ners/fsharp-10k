namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9709 =
    | Foo of Foo9708
    | Bar

[<RequireQualifiedAccess>]
module Foo9709 =
    let foo: Foo9709 = Foo9709.Foo Foo9708.foo

    let tryGetFoo (foo: Foo9709) : Foo9708 option =
        match foo with
        | Foo9709.Foo foo -> Some foo
        | Foo9709.Bar -> None
