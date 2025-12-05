namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9211 =
    | Foo of Foo9210
    | Bar

[<RequireQualifiedAccess>]
module Foo9211 =
    let foo: Foo9211 = Foo9211.Foo Foo9210.foo

    let tryGetFoo (foo: Foo9211) : Foo9210 option =
        match foo with
        | Foo9211.Foo foo -> Some foo
        | Foo9211.Bar -> None
