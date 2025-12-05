namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6862 =
    | Foo of Foo6861
    | Bar

[<RequireQualifiedAccess>]
module Foo6862 =
    let foo: Foo6862 = Foo6862.Foo Foo6861.foo

    let tryGetFoo (foo: Foo6862) : Foo6861 option =
        match foo with
        | Foo6862.Foo foo -> Some foo
        | Foo6862.Bar -> None
