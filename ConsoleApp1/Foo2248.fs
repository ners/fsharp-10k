namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2248 =
    | Foo of Foo2247
    | Bar

[<RequireQualifiedAccess>]
module Foo2248 =
    let foo: Foo2248 = Foo2248.Foo Foo2247.foo

    let tryGetFoo (foo: Foo2248) : Foo2247 option =
        match foo with
        | Foo2248.Foo foo -> Some foo
        | Foo2248.Bar -> None
