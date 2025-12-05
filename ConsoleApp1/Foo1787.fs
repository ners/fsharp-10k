namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1787 =
    | Foo of Foo1786
    | Bar

[<RequireQualifiedAccess>]
module Foo1787 =
    let foo: Foo1787 = Foo1787.Foo Foo1786.foo

    let tryGetFoo (foo: Foo1787) : Foo1786 option =
        match foo with
        | Foo1787.Foo foo -> Some foo
        | Foo1787.Bar -> None
