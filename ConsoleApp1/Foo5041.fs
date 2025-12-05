namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5041 =
    | Foo of Foo5040
    | Bar

[<RequireQualifiedAccess>]
module Foo5041 =
    let foo: Foo5041 = Foo5041.Foo Foo5040.foo

    let tryGetFoo (foo: Foo5041) : Foo5040 option =
        match foo with
        | Foo5041.Foo foo -> Some foo
        | Foo5041.Bar -> None
