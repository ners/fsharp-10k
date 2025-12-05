namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6248 =
    | Foo of Foo6247
    | Bar

[<RequireQualifiedAccess>]
module Foo6248 =
    let foo: Foo6248 = Foo6248.Foo Foo6247.foo

    let tryGetFoo (foo: Foo6248) : Foo6247 option =
        match foo with
        | Foo6248.Foo foo -> Some foo
        | Foo6248.Bar -> None
