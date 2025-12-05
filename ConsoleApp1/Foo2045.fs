namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2045 =
    | Foo of Foo2044
    | Bar

[<RequireQualifiedAccess>]
module Foo2045 =
    let foo: Foo2045 = Foo2045.Foo Foo2044.foo

    let tryGetFoo (foo: Foo2045) : Foo2044 option =
        match foo with
        | Foo2045.Foo foo -> Some foo
        | Foo2045.Bar -> None
