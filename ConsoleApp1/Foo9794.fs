namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9794 =
    | Foo of Foo9793
    | Bar

[<RequireQualifiedAccess>]
module Foo9794 =
    let foo: Foo9794 = Foo9794.Foo Foo9793.foo

    let tryGetFoo (foo: Foo9794) : Foo9793 option =
        match foo with
        | Foo9794.Foo foo -> Some foo
        | Foo9794.Bar -> None
