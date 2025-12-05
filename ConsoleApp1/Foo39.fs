namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo39 =
    | Foo of Foo38
    | Bar

[<RequireQualifiedAccess>]
module Foo39 =
    let foo: Foo39 = Foo39.Foo Foo38.foo

    let tryGetFoo (foo: Foo39) : Foo38 option =
        match foo with
        | Foo39.Foo foo -> Some foo
        | Foo39.Bar -> None
