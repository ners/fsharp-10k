namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5959 =
    | Foo of Foo5958
    | Bar

[<RequireQualifiedAccess>]
module Foo5959 =
    let foo: Foo5959 = Foo5959.Foo Foo5958.foo

    let tryGetFoo (foo: Foo5959) : Foo5958 option =
        match foo with
        | Foo5959.Foo foo -> Some foo
        | Foo5959.Bar -> None
