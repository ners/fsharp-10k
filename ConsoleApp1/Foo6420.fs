namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6420 =
    | Foo of Foo6419
    | Bar

[<RequireQualifiedAccess>]
module Foo6420 =
    let foo: Foo6420 = Foo6420.Foo Foo6419.foo

    let tryGetFoo (foo: Foo6420) : Foo6419 option =
        match foo with
        | Foo6420.Foo foo -> Some foo
        | Foo6420.Bar -> None
