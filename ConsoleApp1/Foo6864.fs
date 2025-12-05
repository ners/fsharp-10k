namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6864 =
    | Foo of Foo6863
    | Bar

[<RequireQualifiedAccess>]
module Foo6864 =
    let foo: Foo6864 = Foo6864.Foo Foo6863.foo

    let tryGetFoo (foo: Foo6864) : Foo6863 option =
        match foo with
        | Foo6864.Foo foo -> Some foo
        | Foo6864.Bar -> None
