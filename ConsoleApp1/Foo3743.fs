namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3743 =
    | Foo of Foo3742
    | Bar

[<RequireQualifiedAccess>]
module Foo3743 =
    let foo: Foo3743 = Foo3743.Foo Foo3742.foo

    let tryGetFoo (foo: Foo3743) : Foo3742 option =
        match foo with
        | Foo3743.Foo foo -> Some foo
        | Foo3743.Bar -> None
