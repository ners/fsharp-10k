namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9476 =
    | Foo of Foo9475
    | Bar

[<RequireQualifiedAccess>]
module Foo9476 =
    let foo: Foo9476 = Foo9476.Foo Foo9475.foo

    let tryGetFoo (foo: Foo9476) : Foo9475 option =
        match foo with
        | Foo9476.Foo foo -> Some foo
        | Foo9476.Bar -> None
