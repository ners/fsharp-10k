namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2096 =
    | Foo of Foo2095
    | Bar

[<RequireQualifiedAccess>]
module Foo2096 =
    let foo: Foo2096 = Foo2096.Foo Foo2095.foo

    let tryGetFoo (foo: Foo2096) : Foo2095 option =
        match foo with
        | Foo2096.Foo foo -> Some foo
        | Foo2096.Bar -> None
