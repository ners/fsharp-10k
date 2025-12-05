namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2785 =
    | Foo of Foo2784
    | Bar

[<RequireQualifiedAccess>]
module Foo2785 =
    let foo: Foo2785 = Foo2785.Foo Foo2784.foo

    let tryGetFoo (foo: Foo2785) : Foo2784 option =
        match foo with
        | Foo2785.Foo foo -> Some foo
        | Foo2785.Bar -> None
