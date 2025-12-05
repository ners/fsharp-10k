namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2377 =
    | Foo of Foo2376
    | Bar

[<RequireQualifiedAccess>]
module Foo2377 =
    let foo: Foo2377 = Foo2377.Foo Foo2376.foo

    let tryGetFoo (foo: Foo2377) : Foo2376 option =
        match foo with
        | Foo2377.Foo foo -> Some foo
        | Foo2377.Bar -> None
