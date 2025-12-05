namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2409 =
    | Foo of Foo2408
    | Bar

[<RequireQualifiedAccess>]
module Foo2409 =
    let foo: Foo2409 = Foo2409.Foo Foo2408.foo

    let tryGetFoo (foo: Foo2409) : Foo2408 option =
        match foo with
        | Foo2409.Foo foo -> Some foo
        | Foo2409.Bar -> None
