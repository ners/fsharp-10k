namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9801 =
    | Foo of Foo9800
    | Bar

[<RequireQualifiedAccess>]
module Foo9801 =
    let foo: Foo9801 = Foo9801.Foo Foo9800.foo

    let tryGetFoo (foo: Foo9801) : Foo9800 option =
        match foo with
        | Foo9801.Foo foo -> Some foo
        | Foo9801.Bar -> None
