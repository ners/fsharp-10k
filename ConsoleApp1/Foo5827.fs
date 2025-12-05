namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5827 =
    | Foo of Foo5826
    | Bar

[<RequireQualifiedAccess>]
module Foo5827 =
    let foo: Foo5827 = Foo5827.Foo Foo5826.foo

    let tryGetFoo (foo: Foo5827) : Foo5826 option =
        match foo with
        | Foo5827.Foo foo -> Some foo
        | Foo5827.Bar -> None
