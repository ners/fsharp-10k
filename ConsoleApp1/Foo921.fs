namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo921 =
    | Foo of Foo920
    | Bar

[<RequireQualifiedAccess>]
module Foo921 =
    let foo: Foo921 = Foo921.Foo Foo920.foo

    let tryGetFoo (foo: Foo921) : Foo920 option =
        match foo with
        | Foo921.Foo foo -> Some foo
        | Foo921.Bar -> None
