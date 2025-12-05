namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2864 =
    | Foo of Foo2863
    | Bar

[<RequireQualifiedAccess>]
module Foo2864 =
    let foo: Foo2864 = Foo2864.Foo Foo2863.foo

    let tryGetFoo (foo: Foo2864) : Foo2863 option =
        match foo with
        | Foo2864.Foo foo -> Some foo
        | Foo2864.Bar -> None
