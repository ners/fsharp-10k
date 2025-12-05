namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5142 =
    | Foo of Foo5141
    | Bar

[<RequireQualifiedAccess>]
module Foo5142 =
    let foo: Foo5142 = Foo5142.Foo Foo5141.foo

    let tryGetFoo (foo: Foo5142) : Foo5141 option =
        match foo with
        | Foo5142.Foo foo -> Some foo
        | Foo5142.Bar -> None
