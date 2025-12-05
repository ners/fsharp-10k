namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5787 =
    | Foo of Foo5786
    | Bar

[<RequireQualifiedAccess>]
module Foo5787 =
    let foo: Foo5787 = Foo5787.Foo Foo5786.foo

    let tryGetFoo (foo: Foo5787) : Foo5786 option =
        match foo with
        | Foo5787.Foo foo -> Some foo
        | Foo5787.Bar -> None
