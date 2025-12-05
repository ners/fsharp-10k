namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5816 =
    | Foo of Foo5815
    | Bar

[<RequireQualifiedAccess>]
module Foo5816 =
    let foo: Foo5816 = Foo5816.Foo Foo5815.foo

    let tryGetFoo (foo: Foo5816) : Foo5815 option =
        match foo with
        | Foo5816.Foo foo -> Some foo
        | Foo5816.Bar -> None
