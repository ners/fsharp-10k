namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo330 =
    | Foo of Foo329
    | Bar

[<RequireQualifiedAccess>]
module Foo330 =
    let foo: Foo330 = Foo330.Foo Foo329.foo

    let tryGetFoo (foo: Foo330) : Foo329 option =
        match foo with
        | Foo330.Foo foo -> Some foo
        | Foo330.Bar -> None
