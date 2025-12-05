namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6100 =
    | Foo of Foo6099
    | Bar

[<RequireQualifiedAccess>]
module Foo6100 =
    let foo: Foo6100 = Foo6100.Foo Foo6099.foo

    let tryGetFoo (foo: Foo6100) : Foo6099 option =
        match foo with
        | Foo6100.Foo foo -> Some foo
        | Foo6100.Bar -> None
