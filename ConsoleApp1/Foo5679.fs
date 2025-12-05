namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5679 =
    | Foo of Foo5678
    | Bar

[<RequireQualifiedAccess>]
module Foo5679 =
    let foo: Foo5679 = Foo5679.Foo Foo5678.foo

    let tryGetFoo (foo: Foo5679) : Foo5678 option =
        match foo with
        | Foo5679.Foo foo -> Some foo
        | Foo5679.Bar -> None
