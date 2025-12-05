namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo467 =
    | Foo of Foo466
    | Bar

[<RequireQualifiedAccess>]
module Foo467 =
    let foo: Foo467 = Foo467.Foo Foo466.foo

    let tryGetFoo (foo: Foo467) : Foo466 option =
        match foo with
        | Foo467.Foo foo -> Some foo
        | Foo467.Bar -> None
