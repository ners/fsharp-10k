namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5034 =
    | Foo of Foo5033
    | Bar

[<RequireQualifiedAccess>]
module Foo5034 =
    let foo: Foo5034 = Foo5034.Foo Foo5033.foo

    let tryGetFoo (foo: Foo5034) : Foo5033 option =
        match foo with
        | Foo5034.Foo foo -> Some foo
        | Foo5034.Bar -> None
