namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5680 =
    | Foo of Foo5679
    | Bar

[<RequireQualifiedAccess>]
module Foo5680 =
    let foo: Foo5680 = Foo5680.Foo Foo5679.foo

    let tryGetFoo (foo: Foo5680) : Foo5679 option =
        match foo with
        | Foo5680.Foo foo -> Some foo
        | Foo5680.Bar -> None
