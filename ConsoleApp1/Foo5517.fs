namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5517 =
    | Foo of Foo5516
    | Bar

[<RequireQualifiedAccess>]
module Foo5517 =
    let foo: Foo5517 = Foo5517.Foo Foo5516.foo

    let tryGetFoo (foo: Foo5517) : Foo5516 option =
        match foo with
        | Foo5517.Foo foo -> Some foo
        | Foo5517.Bar -> None
