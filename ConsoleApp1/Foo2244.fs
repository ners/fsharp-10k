namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2244 =
    | Foo of Foo2243
    | Bar

[<RequireQualifiedAccess>]
module Foo2244 =
    let foo: Foo2244 = Foo2244.Foo Foo2243.foo

    let tryGetFoo (foo: Foo2244) : Foo2243 option =
        match foo with
        | Foo2244.Foo foo -> Some foo
        | Foo2244.Bar -> None
