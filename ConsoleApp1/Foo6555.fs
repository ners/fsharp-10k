namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6555 =
    | Foo of Foo6554
    | Bar

[<RequireQualifiedAccess>]
module Foo6555 =
    let foo: Foo6555 = Foo6555.Foo Foo6554.foo

    let tryGetFoo (foo: Foo6555) : Foo6554 option =
        match foo with
        | Foo6555.Foo foo -> Some foo
        | Foo6555.Bar -> None
