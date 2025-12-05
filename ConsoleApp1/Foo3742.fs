namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3742 =
    | Foo of Foo3741
    | Bar

[<RequireQualifiedAccess>]
module Foo3742 =
    let foo: Foo3742 = Foo3742.Foo Foo3741.foo

    let tryGetFoo (foo: Foo3742) : Foo3741 option =
        match foo with
        | Foo3742.Foo foo -> Some foo
        | Foo3742.Bar -> None
