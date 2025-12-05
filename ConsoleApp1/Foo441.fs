namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo441 =
    | Foo of Foo440
    | Bar

[<RequireQualifiedAccess>]
module Foo441 =
    let foo: Foo441 = Foo441.Foo Foo440.foo

    let tryGetFoo (foo: Foo441) : Foo440 option =
        match foo with
        | Foo441.Foo foo -> Some foo
        | Foo441.Bar -> None
