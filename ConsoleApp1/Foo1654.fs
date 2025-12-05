namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1654 =
    | Foo of Foo1653
    | Bar

[<RequireQualifiedAccess>]
module Foo1654 =
    let foo: Foo1654 = Foo1654.Foo Foo1653.foo

    let tryGetFoo (foo: Foo1654) : Foo1653 option =
        match foo with
        | Foo1654.Foo foo -> Some foo
        | Foo1654.Bar -> None
