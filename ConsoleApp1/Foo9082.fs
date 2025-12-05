namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9082 =
    | Foo of Foo9081
    | Bar

[<RequireQualifiedAccess>]
module Foo9082 =
    let foo: Foo9082 = Foo9082.Foo Foo9081.foo

    let tryGetFoo (foo: Foo9082) : Foo9081 option =
        match foo with
        | Foo9082.Foo foo -> Some foo
        | Foo9082.Bar -> None
