namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2306 =
    | Foo of Foo2305
    | Bar

[<RequireQualifiedAccess>]
module Foo2306 =
    let foo: Foo2306 = Foo2306.Foo Foo2305.foo

    let tryGetFoo (foo: Foo2306) : Foo2305 option =
        match foo with
        | Foo2306.Foo foo -> Some foo
        | Foo2306.Bar -> None
