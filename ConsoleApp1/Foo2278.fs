namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2278 =
    | Foo of Foo2277
    | Bar

[<RequireQualifiedAccess>]
module Foo2278 =
    let foo: Foo2278 = Foo2278.Foo Foo2277.foo

    let tryGetFoo (foo: Foo2278) : Foo2277 option =
        match foo with
        | Foo2278.Foo foo -> Some foo
        | Foo2278.Bar -> None
