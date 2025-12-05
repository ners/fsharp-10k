namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2264 =
    | Foo of Foo2263
    | Bar

[<RequireQualifiedAccess>]
module Foo2264 =
    let foo: Foo2264 = Foo2264.Foo Foo2263.foo

    let tryGetFoo (foo: Foo2264) : Foo2263 option =
        match foo with
        | Foo2264.Foo foo -> Some foo
        | Foo2264.Bar -> None
