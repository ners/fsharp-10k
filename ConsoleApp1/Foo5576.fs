namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5576 =
    | Foo of Foo5575
    | Bar

[<RequireQualifiedAccess>]
module Foo5576 =
    let foo: Foo5576 = Foo5576.Foo Foo5575.foo

    let tryGetFoo (foo: Foo5576) : Foo5575 option =
        match foo with
        | Foo5576.Foo foo -> Some foo
        | Foo5576.Bar -> None
