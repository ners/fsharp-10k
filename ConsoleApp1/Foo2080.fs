namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2080 =
    | Foo of Foo2079
    | Bar

[<RequireQualifiedAccess>]
module Foo2080 =
    let foo: Foo2080 = Foo2080.Foo Foo2079.foo

    let tryGetFoo (foo: Foo2080) : Foo2079 option =
        match foo with
        | Foo2080.Foo foo -> Some foo
        | Foo2080.Bar -> None
