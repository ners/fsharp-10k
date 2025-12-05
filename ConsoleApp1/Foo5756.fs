namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5756 =
    | Foo of Foo5755
    | Bar

[<RequireQualifiedAccess>]
module Foo5756 =
    let foo: Foo5756 = Foo5756.Foo Foo5755.foo

    let tryGetFoo (foo: Foo5756) : Foo5755 option =
        match foo with
        | Foo5756.Foo foo -> Some foo
        | Foo5756.Bar -> None
