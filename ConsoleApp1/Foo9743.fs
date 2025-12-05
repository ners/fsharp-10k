namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9743 =
    | Foo of Foo9742
    | Bar

[<RequireQualifiedAccess>]
module Foo9743 =
    let foo: Foo9743 = Foo9743.Foo Foo9742.foo

    let tryGetFoo (foo: Foo9743) : Foo9742 option =
        match foo with
        | Foo9743.Foo foo -> Some foo
        | Foo9743.Bar -> None
