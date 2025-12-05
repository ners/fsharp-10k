namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2818 =
    | Foo of Foo2817
    | Bar

[<RequireQualifiedAccess>]
module Foo2818 =
    let foo: Foo2818 = Foo2818.Foo Foo2817.foo

    let tryGetFoo (foo: Foo2818) : Foo2817 option =
        match foo with
        | Foo2818.Foo foo -> Some foo
        | Foo2818.Bar -> None
