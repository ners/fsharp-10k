namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6099 =
    | Foo of Foo6098
    | Bar

[<RequireQualifiedAccess>]
module Foo6099 =
    let foo: Foo6099 = Foo6099.Foo Foo6098.foo

    let tryGetFoo (foo: Foo6099) : Foo6098 option =
        match foo with
        | Foo6099.Foo foo -> Some foo
        | Foo6099.Bar -> None
