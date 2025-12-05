namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9464 =
    | Foo of Foo9463
    | Bar

[<RequireQualifiedAccess>]
module Foo9464 =
    let foo: Foo9464 = Foo9464.Foo Foo9463.foo

    let tryGetFoo (foo: Foo9464) : Foo9463 option =
        match foo with
        | Foo9464.Foo foo -> Some foo
        | Foo9464.Bar -> None
