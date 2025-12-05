namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5815 =
    | Foo of Foo5814
    | Bar

[<RequireQualifiedAccess>]
module Foo5815 =
    let foo: Foo5815 = Foo5815.Foo Foo5814.foo

    let tryGetFoo (foo: Foo5815) : Foo5814 option =
        match foo with
        | Foo5815.Foo foo -> Some foo
        | Foo5815.Bar -> None
