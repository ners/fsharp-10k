namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6341 =
    | Foo of Foo6340
    | Bar

[<RequireQualifiedAccess>]
module Foo6341 =
    let foo: Foo6341 = Foo6341.Foo Foo6340.foo

    let tryGetFoo (foo: Foo6341) : Foo6340 option =
        match foo with
        | Foo6341.Foo foo -> Some foo
        | Foo6341.Bar -> None
