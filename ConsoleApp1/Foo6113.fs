namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6113 =
    | Foo of Foo6112
    | Bar

[<RequireQualifiedAccess>]
module Foo6113 =
    let foo: Foo6113 = Foo6113.Foo Foo6112.foo

    let tryGetFoo (foo: Foo6113) : Foo6112 option =
        match foo with
        | Foo6113.Foo foo -> Some foo
        | Foo6113.Bar -> None
