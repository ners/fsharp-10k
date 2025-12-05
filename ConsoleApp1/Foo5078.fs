namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5078 =
    | Foo of Foo5077
    | Bar

[<RequireQualifiedAccess>]
module Foo5078 =
    let foo: Foo5078 = Foo5078.Foo Foo5077.foo

    let tryGetFoo (foo: Foo5078) : Foo5077 option =
        match foo with
        | Foo5078.Foo foo -> Some foo
        | Foo5078.Bar -> None
