namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5790 =
    | Foo of Foo5789
    | Bar

[<RequireQualifiedAccess>]
module Foo5790 =
    let foo: Foo5790 = Foo5790.Foo Foo5789.foo

    let tryGetFoo (foo: Foo5790) : Foo5789 option =
        match foo with
        | Foo5790.Foo foo -> Some foo
        | Foo5790.Bar -> None
