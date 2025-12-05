namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6340 =
    | Foo of Foo6339
    | Bar

[<RequireQualifiedAccess>]
module Foo6340 =
    let foo: Foo6340 = Foo6340.Foo Foo6339.foo

    let tryGetFoo (foo: Foo6340) : Foo6339 option =
        match foo with
        | Foo6340.Foo foo -> Some foo
        | Foo6340.Bar -> None
