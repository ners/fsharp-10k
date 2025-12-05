namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1725 =
    | Foo of Foo1724
    | Bar

[<RequireQualifiedAccess>]
module Foo1725 =
    let foo: Foo1725 = Foo1725.Foo Foo1724.foo

    let tryGetFoo (foo: Foo1725) : Foo1724 option =
        match foo with
        | Foo1725.Foo foo -> Some foo
        | Foo1725.Bar -> None
