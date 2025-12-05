namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9604 =
    | Foo of Foo9603
    | Bar

[<RequireQualifiedAccess>]
module Foo9604 =
    let foo: Foo9604 = Foo9604.Foo Foo9603.foo

    let tryGetFoo (foo: Foo9604) : Foo9603 option =
        match foo with
        | Foo9604.Foo foo -> Some foo
        | Foo9604.Bar -> None
