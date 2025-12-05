namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4787 =
    | Foo of Foo4786
    | Bar

[<RequireQualifiedAccess>]
module Foo4787 =
    let foo: Foo4787 = Foo4787.Foo Foo4786.foo

    let tryGetFoo (foo: Foo4787) : Foo4786 option =
        match foo with
        | Foo4787.Foo foo -> Some foo
        | Foo4787.Bar -> None
