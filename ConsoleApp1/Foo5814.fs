namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5814 =
    | Foo of Foo5813
    | Bar

[<RequireQualifiedAccess>]
module Foo5814 =
    let foo: Foo5814 = Foo5814.Foo Foo5813.foo

    let tryGetFoo (foo: Foo5814) : Foo5813 option =
        match foo with
        | Foo5814.Foo foo -> Some foo
        | Foo5814.Bar -> None
