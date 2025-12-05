namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2313 =
    | Foo of Foo2312
    | Bar

[<RequireQualifiedAccess>]
module Foo2313 =
    let foo: Foo2313 = Foo2313.Foo Foo2312.foo

    let tryGetFoo (foo: Foo2313) : Foo2312 option =
        match foo with
        | Foo2313.Foo foo -> Some foo
        | Foo2313.Bar -> None
