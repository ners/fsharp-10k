namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6360 =
    | Foo of Foo6359
    | Bar

[<RequireQualifiedAccess>]
module Foo6360 =
    let foo: Foo6360 = Foo6360.Foo Foo6359.foo

    let tryGetFoo (foo: Foo6360) : Foo6359 option =
        match foo with
        | Foo6360.Foo foo -> Some foo
        | Foo6360.Bar -> None
