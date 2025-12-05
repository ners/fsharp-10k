namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6357 =
    | Foo of Foo6356
    | Bar

[<RequireQualifiedAccess>]
module Foo6357 =
    let foo: Foo6357 = Foo6357.Foo Foo6356.foo

    let tryGetFoo (foo: Foo6357) : Foo6356 option =
        match foo with
        | Foo6357.Foo foo -> Some foo
        | Foo6357.Bar -> None
