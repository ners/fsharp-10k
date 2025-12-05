namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1688 =
    | Foo of Foo1687
    | Bar

[<RequireQualifiedAccess>]
module Foo1688 =
    let foo: Foo1688 = Foo1688.Foo Foo1687.foo

    let tryGetFoo (foo: Foo1688) : Foo1687 option =
        match foo with
        | Foo1688.Foo foo -> Some foo
        | Foo1688.Bar -> None
