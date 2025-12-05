namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9793 =
    | Foo of Foo9792
    | Bar

[<RequireQualifiedAccess>]
module Foo9793 =
    let foo: Foo9793 = Foo9793.Foo Foo9792.foo

    let tryGetFoo (foo: Foo9793) : Foo9792 option =
        match foo with
        | Foo9793.Foo foo -> Some foo
        | Foo9793.Bar -> None
