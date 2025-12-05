namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5079 =
    | Foo of Foo5078
    | Bar

[<RequireQualifiedAccess>]
module Foo5079 =
    let foo: Foo5079 = Foo5079.Foo Foo5078.foo

    let tryGetFoo (foo: Foo5079) : Foo5078 option =
        match foo with
        | Foo5079.Foo foo -> Some foo
        | Foo5079.Bar -> None
