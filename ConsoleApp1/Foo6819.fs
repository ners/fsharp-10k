namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6819 =
    | Foo of Foo6818
    | Bar

[<RequireQualifiedAccess>]
module Foo6819 =
    let foo: Foo6819 = Foo6819.Foo Foo6818.foo

    let tryGetFoo (foo: Foo6819) : Foo6818 option =
        match foo with
        | Foo6819.Foo foo -> Some foo
        | Foo6819.Bar -> None
