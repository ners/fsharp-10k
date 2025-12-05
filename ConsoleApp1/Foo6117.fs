namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6117 =
    | Foo of Foo6116
    | Bar

[<RequireQualifiedAccess>]
module Foo6117 =
    let foo: Foo6117 = Foo6117.Foo Foo6116.foo

    let tryGetFoo (foo: Foo6117) : Foo6116 option =
        match foo with
        | Foo6117.Foo foo -> Some foo
        | Foo6117.Bar -> None
