namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6818 =
    | Foo of Foo6817
    | Bar

[<RequireQualifiedAccess>]
module Foo6818 =
    let foo: Foo6818 = Foo6818.Foo Foo6817.foo

    let tryGetFoo (foo: Foo6818) : Foo6817 option =
        match foo with
        | Foo6818.Foo foo -> Some foo
        | Foo6818.Bar -> None
