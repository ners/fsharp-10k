namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6287 =
    | Foo of Foo6286
    | Bar

[<RequireQualifiedAccess>]
module Foo6287 =
    let foo: Foo6287 = Foo6287.Foo Foo6286.foo

    let tryGetFoo (foo: Foo6287) : Foo6286 option =
        match foo with
        | Foo6287.Foo foo -> Some foo
        | Foo6287.Bar -> None
