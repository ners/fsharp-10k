namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6458 =
    | Foo of Foo6457
    | Bar

[<RequireQualifiedAccess>]
module Foo6458 =
    let foo: Foo6458 = Foo6458.Foo Foo6457.foo

    let tryGetFoo (foo: Foo6458) : Foo6457 option =
        match foo with
        | Foo6458.Foo foo -> Some foo
        | Foo6458.Bar -> None
