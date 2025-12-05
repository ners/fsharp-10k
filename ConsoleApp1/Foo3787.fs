namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3787 =
    | Foo of Foo3786
    | Bar

[<RequireQualifiedAccess>]
module Foo3787 =
    let foo: Foo3787 = Foo3787.Foo Foo3786.foo

    let tryGetFoo (foo: Foo3787) : Foo3786 option =
        match foo with
        | Foo3787.Foo foo -> Some foo
        | Foo3787.Bar -> None
