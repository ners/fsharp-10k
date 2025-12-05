namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2654 =
    | Foo of Foo2653
    | Bar

[<RequireQualifiedAccess>]
module Foo2654 =
    let foo: Foo2654 = Foo2654.Foo Foo2653.foo

    let tryGetFoo (foo: Foo2654) : Foo2653 option =
        match foo with
        | Foo2654.Foo foo -> Some foo
        | Foo2654.Bar -> None
