namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9803 =
    | Foo of Foo9802
    | Bar

[<RequireQualifiedAccess>]
module Foo9803 =
    let foo: Foo9803 = Foo9803.Foo Foo9802.foo

    let tryGetFoo (foo: Foo9803) : Foo9802 option =
        match foo with
        | Foo9803.Foo foo -> Some foo
        | Foo9803.Bar -> None
