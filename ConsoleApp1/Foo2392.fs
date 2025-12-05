namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2392 =
    | Foo of Foo2391
    | Bar

[<RequireQualifiedAccess>]
module Foo2392 =
    let foo: Foo2392 = Foo2392.Foo Foo2391.foo

    let tryGetFoo (foo: Foo2392) : Foo2391 option =
        match foo with
        | Foo2392.Foo foo -> Some foo
        | Foo2392.Bar -> None
