namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2671 =
    | Foo of Foo2670
    | Bar

[<RequireQualifiedAccess>]
module Foo2671 =
    let foo: Foo2671 = Foo2671.Foo Foo2670.foo

    let tryGetFoo (foo: Foo2671) : Foo2670 option =
        match foo with
        | Foo2671.Foo foo -> Some foo
        | Foo2671.Bar -> None
