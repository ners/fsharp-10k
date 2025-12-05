namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5085 =
    | Foo of Foo5084
    | Bar

[<RequireQualifiedAccess>]
module Foo5085 =
    let foo: Foo5085 = Foo5085.Foo Foo5084.foo

    let tryGetFoo (foo: Foo5085) : Foo5084 option =
        match foo with
        | Foo5085.Foo foo -> Some foo
        | Foo5085.Bar -> None
