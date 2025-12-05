namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2384 =
    | Foo of Foo2383
    | Bar

[<RequireQualifiedAccess>]
module Foo2384 =
    let foo: Foo2384 = Foo2384.Foo Foo2383.foo

    let tryGetFoo (foo: Foo2384) : Foo2383 option =
        match foo with
        | Foo2384.Foo foo -> Some foo
        | Foo2384.Bar -> None
