namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6710 =
    | Foo of Foo6709
    | Bar

[<RequireQualifiedAccess>]
module Foo6710 =
    let foo: Foo6710 = Foo6710.Foo Foo6709.foo

    let tryGetFoo (foo: Foo6710) : Foo6709 option =
        match foo with
        | Foo6710.Foo foo -> Some foo
        | Foo6710.Bar -> None
