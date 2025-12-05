namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9526 =
    | Foo of Foo9525
    | Bar

[<RequireQualifiedAccess>]
module Foo9526 =
    let foo: Foo9526 = Foo9526.Foo Foo9525.foo

    let tryGetFoo (foo: Foo9526) : Foo9525 option =
        match foo with
        | Foo9526.Foo foo -> Some foo
        | Foo9526.Bar -> None
