namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6137 =
    | Foo of Foo6136
    | Bar

[<RequireQualifiedAccess>]
module Foo6137 =
    let foo: Foo6137 = Foo6137.Foo Foo6136.foo

    let tryGetFoo (foo: Foo6137) : Foo6136 option =
        match foo with
        | Foo6137.Foo foo -> Some foo
        | Foo6137.Bar -> None
