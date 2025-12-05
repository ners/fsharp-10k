namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5150 =
    | Foo of Foo5149
    | Bar

[<RequireQualifiedAccess>]
module Foo5150 =
    let foo: Foo5150 = Foo5150.Foo Foo5149.foo

    let tryGetFoo (foo: Foo5150) : Foo5149 option =
        match foo with
        | Foo5150.Foo foo -> Some foo
        | Foo5150.Bar -> None
