namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6739 =
    | Foo of Foo6738
    | Bar

[<RequireQualifiedAccess>]
module Foo6739 =
    let foo: Foo6739 = Foo6739.Foo Foo6738.foo

    let tryGetFoo (foo: Foo6739) : Foo6738 option =
        match foo with
        | Foo6739.Foo foo -> Some foo
        | Foo6739.Bar -> None
