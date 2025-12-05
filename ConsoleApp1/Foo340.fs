namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo340 =
    | Foo of Foo339
    | Bar

[<RequireQualifiedAccess>]
module Foo340 =
    let foo: Foo340 = Foo340.Foo Foo339.foo

    let tryGetFoo (foo: Foo340) : Foo339 option =
        match foo with
        | Foo340.Foo foo -> Some foo
        | Foo340.Bar -> None
