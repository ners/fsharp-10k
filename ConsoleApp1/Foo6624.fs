namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6624 =
    | Foo of Foo6623
    | Bar

[<RequireQualifiedAccess>]
module Foo6624 =
    let foo: Foo6624 = Foo6624.Foo Foo6623.foo

    let tryGetFoo (foo: Foo6624) : Foo6623 option =
        match foo with
        | Foo6624.Foo foo -> Some foo
        | Foo6624.Bar -> None
