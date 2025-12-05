namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9193 =
    | Foo of Foo9192
    | Bar

[<RequireQualifiedAccess>]
module Foo9193 =
    let foo: Foo9193 = Foo9193.Foo Foo9192.foo

    let tryGetFoo (foo: Foo9193) : Foo9192 option =
        match foo with
        | Foo9193.Foo foo -> Some foo
        | Foo9193.Bar -> None
