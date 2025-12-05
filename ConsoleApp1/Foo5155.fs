namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5155 =
    | Foo of Foo5154
    | Bar

[<RequireQualifiedAccess>]
module Foo5155 =
    let foo: Foo5155 = Foo5155.Foo Foo5154.foo

    let tryGetFoo (foo: Foo5155) : Foo5154 option =
        match foo with
        | Foo5155.Foo foo -> Some foo
        | Foo5155.Bar -> None
