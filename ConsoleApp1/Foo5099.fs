namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5099 =
    | Foo of Foo5098
    | Bar

[<RequireQualifiedAccess>]
module Foo5099 =
    let foo: Foo5099 = Foo5099.Foo Foo5098.foo

    let tryGetFoo (foo: Foo5099) : Foo5098 option =
        match foo with
        | Foo5099.Foo foo -> Some foo
        | Foo5099.Bar -> None
