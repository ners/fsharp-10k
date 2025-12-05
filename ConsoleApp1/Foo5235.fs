namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5235 =
    | Foo of Foo5234
    | Bar

[<RequireQualifiedAccess>]
module Foo5235 =
    let foo: Foo5235 = Foo5235.Foo Foo5234.foo

    let tryGetFoo (foo: Foo5235) : Foo5234 option =
        match foo with
        | Foo5235.Foo foo -> Some foo
        | Foo5235.Bar -> None
