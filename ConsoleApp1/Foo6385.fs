namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6385 =
    | Foo of Foo6384
    | Bar

[<RequireQualifiedAccess>]
module Foo6385 =
    let foo: Foo6385 = Foo6385.Foo Foo6384.foo

    let tryGetFoo (foo: Foo6385) : Foo6384 option =
        match foo with
        | Foo6385.Foo foo -> Some foo
        | Foo6385.Bar -> None
