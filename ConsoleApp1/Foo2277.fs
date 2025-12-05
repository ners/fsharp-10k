namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2277 =
    | Foo of Foo2276
    | Bar

[<RequireQualifiedAccess>]
module Foo2277 =
    let foo: Foo2277 = Foo2277.Foo Foo2276.foo

    let tryGetFoo (foo: Foo2277) : Foo2276 option =
        match foo with
        | Foo2277.Foo foo -> Some foo
        | Foo2277.Bar -> None
