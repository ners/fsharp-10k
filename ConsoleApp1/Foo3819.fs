namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3819 =
    | Foo of Foo3818
    | Bar

[<RequireQualifiedAccess>]
module Foo3819 =
    let foo: Foo3819 = Foo3819.Foo Foo3818.foo

    let tryGetFoo (foo: Foo3819) : Foo3818 option =
        match foo with
        | Foo3819.Foo foo -> Some foo
        | Foo3819.Bar -> None
