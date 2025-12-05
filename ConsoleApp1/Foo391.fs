namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo391 =
    | Foo of Foo390
    | Bar

[<RequireQualifiedAccess>]
module Foo391 =
    let foo: Foo391 = Foo391.Foo Foo390.foo

    let tryGetFoo (foo: Foo391) : Foo390 option =
        match foo with
        | Foo391.Foo foo -> Some foo
        | Foo391.Bar -> None
