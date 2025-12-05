namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9846 =
    | Foo of Foo9845
    | Bar

[<RequireQualifiedAccess>]
module Foo9846 =
    let foo: Foo9846 = Foo9846.Foo Foo9845.foo

    let tryGetFoo (foo: Foo9846) : Foo9845 option =
        match foo with
        | Foo9846.Foo foo -> Some foo
        | Foo9846.Bar -> None
