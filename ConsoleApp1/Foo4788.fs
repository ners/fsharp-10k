namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4788 =
    | Foo of Foo4787
    | Bar

[<RequireQualifiedAccess>]
module Foo4788 =
    let foo: Foo4788 = Foo4788.Foo Foo4787.foo

    let tryGetFoo (foo: Foo4788) : Foo4787 option =
        match foo with
        | Foo4788.Foo foo -> Some foo
        | Foo4788.Bar -> None
