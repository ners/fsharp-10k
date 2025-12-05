namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6807 =
    | Foo of Foo6806
    | Bar

[<RequireQualifiedAccess>]
module Foo6807 =
    let foo: Foo6807 = Foo6807.Foo Foo6806.foo

    let tryGetFoo (foo: Foo6807) : Foo6806 option =
        match foo with
        | Foo6807.Foo foo -> Some foo
        | Foo6807.Bar -> None
