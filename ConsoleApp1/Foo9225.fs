namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9225 =
    | Foo of Foo9224
    | Bar

[<RequireQualifiedAccess>]
module Foo9225 =
    let foo: Foo9225 = Foo9225.Foo Foo9224.foo

    let tryGetFoo (foo: Foo9225) : Foo9224 option =
        match foo with
        | Foo9225.Foo foo -> Some foo
        | Foo9225.Bar -> None
