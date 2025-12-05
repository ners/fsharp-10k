namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6518 =
    | Foo of Foo6517
    | Bar

[<RequireQualifiedAccess>]
module Foo6518 =
    let foo: Foo6518 = Foo6518.Foo Foo6517.foo

    let tryGetFoo (foo: Foo6518) : Foo6517 option =
        match foo with
        | Foo6518.Foo foo -> Some foo
        | Foo6518.Bar -> None
