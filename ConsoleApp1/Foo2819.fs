namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2819 =
    | Foo of Foo2818
    | Bar

[<RequireQualifiedAccess>]
module Foo2819 =
    let foo: Foo2819 = Foo2819.Foo Foo2818.foo

    let tryGetFoo (foo: Foo2819) : Foo2818 option =
        match foo with
        | Foo2819.Foo foo -> Some foo
        | Foo2819.Bar -> None
