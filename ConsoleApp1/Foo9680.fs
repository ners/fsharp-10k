namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9680 =
    | Foo of Foo9679
    | Bar

[<RequireQualifiedAccess>]
module Foo9680 =
    let foo: Foo9680 = Foo9680.Foo Foo9679.foo

    let tryGetFoo (foo: Foo9680) : Foo9679 option =
        match foo with
        | Foo9680.Foo foo -> Some foo
        | Foo9680.Bar -> None
