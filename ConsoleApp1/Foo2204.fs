namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2204 =
    | Foo of Foo2203
    | Bar

[<RequireQualifiedAccess>]
module Foo2204 =
    let foo: Foo2204 = Foo2204.Foo Foo2203.foo

    let tryGetFoo (foo: Foo2204) : Foo2203 option =
        match foo with
        | Foo2204.Foo foo -> Some foo
        | Foo2204.Bar -> None
