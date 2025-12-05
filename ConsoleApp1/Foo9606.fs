namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9606 =
    | Foo of Foo9605
    | Bar

[<RequireQualifiedAccess>]
module Foo9606 =
    let foo: Foo9606 = Foo9606.Foo Foo9605.foo

    let tryGetFoo (foo: Foo9606) : Foo9605 option =
        match foo with
        | Foo9606.Foo foo -> Some foo
        | Foo9606.Bar -> None
