namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo51 =
    | Foo of Foo50
    | Bar

[<RequireQualifiedAccess>]
module Foo51 =
    let foo: Foo51 = Foo51.Foo Foo50.foo

    let tryGetFoo (foo: Foo51) : Foo50 option =
        match foo with
        | Foo51.Foo foo -> Some foo
        | Foo51.Bar -> None
