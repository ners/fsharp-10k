namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6793 =
    | Foo of Foo6792
    | Bar

[<RequireQualifiedAccess>]
module Foo6793 =
    let foo: Foo6793 = Foo6793.Foo Foo6792.foo

    let tryGetFoo (foo: Foo6793) : Foo6792 option =
        match foo with
        | Foo6793.Foo foo -> Some foo
        | Foo6793.Bar -> None
