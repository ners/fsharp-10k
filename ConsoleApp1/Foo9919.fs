namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9919 =
    | Foo of Foo9918
    | Bar

[<RequireQualifiedAccess>]
module Foo9919 =
    let foo: Foo9919 = Foo9919.Foo Foo9918.foo

    let tryGetFoo (foo: Foo9919) : Foo9918 option =
        match foo with
        | Foo9919.Foo foo -> Some foo
        | Foo9919.Bar -> None
