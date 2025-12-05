namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2405 =
    | Foo of Foo2404
    | Bar

[<RequireQualifiedAccess>]
module Foo2405 =
    let foo: Foo2405 = Foo2405.Foo Foo2404.foo

    let tryGetFoo (foo: Foo2405) : Foo2404 option =
        match foo with
        | Foo2405.Foo foo -> Some foo
        | Foo2405.Bar -> None
