namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9336 =
    | Foo of Foo9335
    | Bar

[<RequireQualifiedAccess>]
module Foo9336 =
    let foo: Foo9336 = Foo9336.Foo Foo9335.foo

    let tryGetFoo (foo: Foo9336) : Foo9335 option =
        match foo with
        | Foo9336.Foo foo -> Some foo
        | Foo9336.Bar -> None
