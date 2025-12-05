namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6863 =
    | Foo of Foo6862
    | Bar

[<RequireQualifiedAccess>]
module Foo6863 =
    let foo: Foo6863 = Foo6863.Foo Foo6862.foo

    let tryGetFoo (foo: Foo6863) : Foo6862 option =
        match foo with
        | Foo6863.Foo foo -> Some foo
        | Foo6863.Bar -> None
