namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2375 =
    | Foo of Foo2374
    | Bar

[<RequireQualifiedAccess>]
module Foo2375 =
    let foo: Foo2375 = Foo2375.Foo Foo2374.foo

    let tryGetFoo (foo: Foo2375) : Foo2374 option =
        match foo with
        | Foo2375.Foo foo -> Some foo
        | Foo2375.Bar -> None
