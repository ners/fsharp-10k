namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo52 =
    | Foo of Foo51
    | Bar

[<RequireQualifiedAccess>]
module Foo52 =
    let foo: Foo52 = Foo52.Foo Foo51.foo

    let tryGetFoo (foo: Foo52) : Foo51 option =
        match foo with
        | Foo52.Foo foo -> Some foo
        | Foo52.Bar -> None
