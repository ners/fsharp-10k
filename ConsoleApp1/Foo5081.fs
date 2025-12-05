namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5081 =
    | Foo of Foo5080
    | Bar

[<RequireQualifiedAccess>]
module Foo5081 =
    let foo: Foo5081 = Foo5081.Foo Foo5080.foo

    let tryGetFoo (foo: Foo5081) : Foo5080 option =
        match foo with
        | Foo5081.Foo foo -> Some foo
        | Foo5081.Bar -> None
