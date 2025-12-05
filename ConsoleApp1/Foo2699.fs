namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2699 =
    | Foo of Foo2698
    | Bar

[<RequireQualifiedAccess>]
module Foo2699 =
    let foo: Foo2699 = Foo2699.Foo Foo2698.foo

    let tryGetFoo (foo: Foo2699) : Foo2698 option =
        match foo with
        | Foo2699.Foo foo -> Some foo
        | Foo2699.Bar -> None
