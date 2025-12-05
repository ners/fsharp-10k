namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9847 =
    | Foo of Foo9846
    | Bar

[<RequireQualifiedAccess>]
module Foo9847 =
    let foo: Foo9847 = Foo9847.Foo Foo9846.foo

    let tryGetFoo (foo: Foo9847) : Foo9846 option =
        match foo with
        | Foo9847.Foo foo -> Some foo
        | Foo9847.Bar -> None
