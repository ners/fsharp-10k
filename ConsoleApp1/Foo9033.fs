namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9033 =
    | Foo of Foo9032
    | Bar

[<RequireQualifiedAccess>]
module Foo9033 =
    let foo: Foo9033 = Foo9033.Foo Foo9032.foo

    let tryGetFoo (foo: Foo9033) : Foo9032 option =
        match foo with
        | Foo9033.Foo foo -> Some foo
        | Foo9033.Bar -> None
