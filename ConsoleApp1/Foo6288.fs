namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6288 =
    | Foo of Foo6287
    | Bar

[<RequireQualifiedAccess>]
module Foo6288 =
    let foo: Foo6288 = Foo6288.Foo Foo6287.foo

    let tryGetFoo (foo: Foo6288) : Foo6287 option =
        match foo with
        | Foo6288.Foo foo -> Some foo
        | Foo6288.Bar -> None
