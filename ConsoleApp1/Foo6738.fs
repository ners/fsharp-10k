namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6738 =
    | Foo of Foo6737
    | Bar

[<RequireQualifiedAccess>]
module Foo6738 =
    let foo: Foo6738 = Foo6738.Foo Foo6737.foo

    let tryGetFoo (foo: Foo6738) : Foo6737 option =
        match foo with
        | Foo6738.Foo foo -> Some foo
        | Foo6738.Bar -> None
