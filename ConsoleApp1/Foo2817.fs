namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2817 =
    | Foo of Foo2816
    | Bar

[<RequireQualifiedAccess>]
module Foo2817 =
    let foo: Foo2817 = Foo2817.Foo Foo2816.foo

    let tryGetFoo (foo: Foo2817) : Foo2816 option =
        match foo with
        | Foo2817.Foo foo -> Some foo
        | Foo2817.Bar -> None
