namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5792 =
    | Foo of Foo5791
    | Bar

[<RequireQualifiedAccess>]
module Foo5792 =
    let foo: Foo5792 = Foo5792.Foo Foo5791.foo

    let tryGetFoo (foo: Foo5792) : Foo5791 option =
        match foo with
        | Foo5792.Foo foo -> Some foo
        | Foo5792.Bar -> None
