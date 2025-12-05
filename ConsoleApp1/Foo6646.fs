namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6646 =
    | Foo of Foo6645
    | Bar

[<RequireQualifiedAccess>]
module Foo6646 =
    let foo: Foo6646 = Foo6646.Foo Foo6645.foo

    let tryGetFoo (foo: Foo6646) : Foo6645 option =
        match foo with
        | Foo6646.Foo foo -> Some foo
        | Foo6646.Bar -> None
