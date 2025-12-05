namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2203 =
    | Foo of Foo2202
    | Bar

[<RequireQualifiedAccess>]
module Foo2203 =
    let foo: Foo2203 = Foo2203.Foo Foo2202.foo

    let tryGetFoo (foo: Foo2203) : Foo2202 option =
        match foo with
        | Foo2203.Foo foo -> Some foo
        | Foo2203.Bar -> None
