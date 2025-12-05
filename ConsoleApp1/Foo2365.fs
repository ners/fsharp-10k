namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2365 =
    | Foo of Foo2364
    | Bar

[<RequireQualifiedAccess>]
module Foo2365 =
    let foo: Foo2365 = Foo2365.Foo Foo2364.foo

    let tryGetFoo (foo: Foo2365) : Foo2364 option =
        match foo with
        | Foo2365.Foo foo -> Some foo
        | Foo2365.Bar -> None
