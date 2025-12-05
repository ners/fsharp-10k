namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9605 =
    | Foo of Foo9604
    | Bar

[<RequireQualifiedAccess>]
module Foo9605 =
    let foo: Foo9605 = Foo9605.Foo Foo9604.foo

    let tryGetFoo (foo: Foo9605) : Foo9604 option =
        match foo with
        | Foo9605.Foo foo -> Some foo
        | Foo9605.Bar -> None
