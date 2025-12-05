namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5080 =
    | Foo of Foo5079
    | Bar

[<RequireQualifiedAccess>]
module Foo5080 =
    let foo: Foo5080 = Foo5080.Foo Foo5079.foo

    let tryGetFoo (foo: Foo5080) : Foo5079 option =
        match foo with
        | Foo5080.Foo foo -> Some foo
        | Foo5080.Bar -> None
