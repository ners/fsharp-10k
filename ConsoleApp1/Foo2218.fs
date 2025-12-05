namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2218 =
    | Foo of Foo2217
    | Bar

[<RequireQualifiedAccess>]
module Foo2218 =
    let foo: Foo2218 = Foo2218.Foo Foo2217.foo

    let tryGetFoo (foo: Foo2218) : Foo2217 option =
        match foo with
        | Foo2218.Foo foo -> Some foo
        | Foo2218.Bar -> None
