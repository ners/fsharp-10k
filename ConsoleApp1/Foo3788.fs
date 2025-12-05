namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3788 =
    | Foo of Foo3787
    | Bar

[<RequireQualifiedAccess>]
module Foo3788 =
    let foo: Foo3788 = Foo3788.Foo Foo3787.foo

    let tryGetFoo (foo: Foo3788) : Foo3787 option =
        match foo with
        | Foo3788.Foo foo -> Some foo
        | Foo3788.Bar -> None
