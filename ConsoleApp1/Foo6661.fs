namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6661 =
    | Foo of Foo6660
    | Bar

[<RequireQualifiedAccess>]
module Foo6661 =
    let foo: Foo6661 = Foo6661.Foo Foo6660.foo

    let tryGetFoo (foo: Foo6661) : Foo6660 option =
        match foo with
        | Foo6661.Foo foo -> Some foo
        | Foo6661.Bar -> None
