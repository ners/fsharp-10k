namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo341 =
    | Foo of Foo340
    | Bar

[<RequireQualifiedAccess>]
module Foo341 =
    let foo: Foo341 = Foo341.Foo Foo340.foo

    let tryGetFoo (foo: Foo341) : Foo340 option =
        match foo with
        | Foo341.Foo foo -> Some foo
        | Foo341.Bar -> None
