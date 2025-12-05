namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6834 =
    | Foo of Foo6833
    | Bar

[<RequireQualifiedAccess>]
module Foo6834 =
    let foo: Foo6834 = Foo6834.Foo Foo6833.foo

    let tryGetFoo (foo: Foo6834) : Foo6833 option =
        match foo with
        | Foo6834.Foo foo -> Some foo
        | Foo6834.Bar -> None
