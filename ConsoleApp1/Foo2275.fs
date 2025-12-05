namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2275 =
    | Foo of Foo2274
    | Bar

[<RequireQualifiedAccess>]
module Foo2275 =
    let foo: Foo2275 = Foo2275.Foo Foo2274.foo

    let tryGetFoo (foo: Foo2275) : Foo2274 option =
        match foo with
        | Foo2275.Foo foo -> Some foo
        | Foo2275.Bar -> None
