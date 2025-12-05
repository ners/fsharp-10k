namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2276 =
    | Foo of Foo2275
    | Bar

[<RequireQualifiedAccess>]
module Foo2276 =
    let foo: Foo2276 = Foo2276.Foo Foo2275.foo

    let tryGetFoo (foo: Foo2276) : Foo2275 option =
        match foo with
        | Foo2276.Foo foo -> Some foo
        | Foo2276.Bar -> None
