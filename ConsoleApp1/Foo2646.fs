namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2646 =
    | Foo of Foo2645
    | Bar

[<RequireQualifiedAccess>]
module Foo2646 =
    let foo: Foo2646 = Foo2646.Foo Foo2645.foo

    let tryGetFoo (foo: Foo2646) : Foo2645 option =
        match foo with
        | Foo2646.Foo foo -> Some foo
        | Foo2646.Bar -> None
