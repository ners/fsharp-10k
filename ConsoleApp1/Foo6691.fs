namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6691 =
    | Foo of Foo6690
    | Bar

[<RequireQualifiedAccess>]
module Foo6691 =
    let foo: Foo6691 = Foo6691.Foo Foo6690.foo

    let tryGetFoo (foo: Foo6691) : Foo6690 option =
        match foo with
        | Foo6691.Foo foo -> Some foo
        | Foo6691.Bar -> None
