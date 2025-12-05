namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6279 =
    | Foo of Foo6278
    | Bar

[<RequireQualifiedAccess>]
module Foo6279 =
    let foo: Foo6279 = Foo6279.Foo Foo6278.foo

    let tryGetFoo (foo: Foo6279) : Foo6278 option =
        match foo with
        | Foo6279.Foo foo -> Some foo
        | Foo6279.Bar -> None
