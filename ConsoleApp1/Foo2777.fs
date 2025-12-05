namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2777 =
    | Foo of Foo2776
    | Bar

[<RequireQualifiedAccess>]
module Foo2777 =
    let foo: Foo2777 = Foo2777.Foo Foo2776.foo

    let tryGetFoo (foo: Foo2777) : Foo2776 option =
        match foo with
        | Foo2777.Foo foo -> Some foo
        | Foo2777.Bar -> None
