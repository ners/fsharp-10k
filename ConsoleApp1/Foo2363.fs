namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2363 =
    | Foo of Foo2362
    | Bar

[<RequireQualifiedAccess>]
module Foo2363 =
    let foo: Foo2363 = Foo2363.Foo Foo2362.foo

    let tryGetFoo (foo: Foo2363) : Foo2362 option =
        match foo with
        | Foo2363.Foo foo -> Some foo
        | Foo2363.Bar -> None
