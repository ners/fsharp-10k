namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2374 =
    | Foo of Foo2373
    | Bar

[<RequireQualifiedAccess>]
module Foo2374 =
    let foo: Foo2374 = Foo2374.Foo Foo2373.foo

    let tryGetFoo (foo: Foo2374) : Foo2373 option =
        match foo with
        | Foo2374.Foo foo -> Some foo
        | Foo2374.Bar -> None
