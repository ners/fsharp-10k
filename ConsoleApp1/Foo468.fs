namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo468 =
    | Foo of Foo467
    | Bar

[<RequireQualifiedAccess>]
module Foo468 =
    let foo: Foo468 = Foo468.Foo Foo467.foo

    let tryGetFoo (foo: Foo468) : Foo467 option =
        match foo with
        | Foo468.Foo foo -> Some foo
        | Foo468.Bar -> None
