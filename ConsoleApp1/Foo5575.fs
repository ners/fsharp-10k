namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5575 =
    | Foo of Foo5574
    | Bar

[<RequireQualifiedAccess>]
module Foo5575 =
    let foo: Foo5575 = Foo5575.Foo Foo5574.foo

    let tryGetFoo (foo: Foo5575) : Foo5574 option =
        match foo with
        | Foo5575.Foo foo -> Some foo
        | Foo5575.Bar -> None
