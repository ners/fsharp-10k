namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2097 =
    | Foo of Foo2096
    | Bar

[<RequireQualifiedAccess>]
module Foo2097 =
    let foo: Foo2097 = Foo2097.Foo Foo2096.foo

    let tryGetFoo (foo: Foo2097) : Foo2096 option =
        match foo with
        | Foo2097.Foo foo -> Some foo
        | Foo2097.Bar -> None
