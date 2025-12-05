namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6631 =
    | Foo of Foo6630
    | Bar

[<RequireQualifiedAccess>]
module Foo6631 =
    let foo: Foo6631 = Foo6631.Foo Foo6630.foo

    let tryGetFoo (foo: Foo6631) : Foo6630 option =
        match foo with
        | Foo6631.Foo foo -> Some foo
        | Foo6631.Bar -> None
