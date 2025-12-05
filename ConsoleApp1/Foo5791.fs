namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5791 =
    | Foo of Foo5790
    | Bar

[<RequireQualifiedAccess>]
module Foo5791 =
    let foo: Foo5791 = Foo5791.Foo Foo5790.foo

    let tryGetFoo (foo: Foo5791) : Foo5790 option =
        match foo with
        | Foo5791.Foo foo -> Some foo
        | Foo5791.Bar -> None
