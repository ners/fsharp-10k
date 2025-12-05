namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6101 =
    | Foo of Foo6100
    | Bar

[<RequireQualifiedAccess>]
module Foo6101 =
    let foo: Foo6101 = Foo6101.Foo Foo6100.foo

    let tryGetFoo (foo: Foo6101) : Foo6100 option =
        match foo with
        | Foo6101.Foo foo -> Some foo
        | Foo6101.Bar -> None
