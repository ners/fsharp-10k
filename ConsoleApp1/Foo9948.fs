namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9948 =
    | Foo of Foo9947
    | Bar

[<RequireQualifiedAccess>]
module Foo9948 =
    let foo: Foo9948 = Foo9948.Foo Foo9947.foo

    let tryGetFoo (foo: Foo9948) : Foo9947 option =
        match foo with
        | Foo9948.Foo foo -> Some foo
        | Foo9948.Bar -> None
