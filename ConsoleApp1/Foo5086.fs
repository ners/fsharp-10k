namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5086 =
    | Foo of Foo5085
    | Bar

[<RequireQualifiedAccess>]
module Foo5086 =
    let foo: Foo5086 = Foo5086.Foo Foo5085.foo

    let tryGetFoo (foo: Foo5086) : Foo5085 option =
        match foo with
        | Foo5086.Foo foo -> Some foo
        | Foo5086.Bar -> None
