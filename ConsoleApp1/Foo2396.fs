namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2396 =
    | Foo of Foo2395
    | Bar

[<RequireQualifiedAccess>]
module Foo2396 =
    let foo: Foo2396 = Foo2396.Foo Foo2395.foo

    let tryGetFoo (foo: Foo2396) : Foo2395 option =
        match foo with
        | Foo2396.Foo foo -> Some foo
        | Foo2396.Bar -> None
