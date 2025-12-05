namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2302 =
    | Foo of Foo2301
    | Bar

[<RequireQualifiedAccess>]
module Foo2302 =
    let foo: Foo2302 = Foo2302.Foo Foo2301.foo

    let tryGetFoo (foo: Foo2302) : Foo2301 option =
        match foo with
        | Foo2302.Foo foo -> Some foo
        | Foo2302.Bar -> None
