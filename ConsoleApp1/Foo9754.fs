namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9754 =
    | Foo of Foo9753
    | Bar

[<RequireQualifiedAccess>]
module Foo9754 =
    let foo: Foo9754 = Foo9754.Foo Foo9753.foo

    let tryGetFoo (foo: Foo9754) : Foo9753 option =
        match foo with
        | Foo9754.Foo foo -> Some foo
        | Foo9754.Bar -> None
