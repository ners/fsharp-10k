namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9802 =
    | Foo of Foo9801
    | Bar

[<RequireQualifiedAccess>]
module Foo9802 =
    let foo: Foo9802 = Foo9802.Foo Foo9801.foo

    let tryGetFoo (foo: Foo9802) : Foo9801 option =
        match foo with
        | Foo9802.Foo foo -> Some foo
        | Foo9802.Bar -> None
