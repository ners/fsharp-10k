namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9529 =
    | Foo of Foo9528
    | Bar

[<RequireQualifiedAccess>]
module Foo9529 =
    let foo: Foo9529 = Foo9529.Foo Foo9528.foo

    let tryGetFoo (foo: Foo9529) : Foo9528 option =
        match foo with
        | Foo9529.Foo foo -> Some foo
        | Foo9529.Bar -> None
