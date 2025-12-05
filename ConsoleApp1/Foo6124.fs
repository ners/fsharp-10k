namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6124 =
    | Foo of Foo6123
    | Bar

[<RequireQualifiedAccess>]
module Foo6124 =
    let foo: Foo6124 = Foo6124.Foo Foo6123.foo

    let tryGetFoo (foo: Foo6124) : Foo6123 option =
        match foo with
        | Foo6124.Foo foo -> Some foo
        | Foo6124.Bar -> None
