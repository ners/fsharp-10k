namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5858 =
    | Foo of Foo5857
    | Bar

[<RequireQualifiedAccess>]
module Foo5858 =
    let foo: Foo5858 = Foo5858.Foo Foo5857.foo

    let tryGetFoo (foo: Foo5858) : Foo5857 option =
        match foo with
        | Foo5858.Foo foo -> Some foo
        | Foo5858.Bar -> None
