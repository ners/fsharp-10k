namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2601 =
    | Foo of Foo2600
    | Bar

[<RequireQualifiedAccess>]
module Foo2601 =
    let foo: Foo2601 = Foo2601.Foo Foo2600.foo

    let tryGetFoo (foo: Foo2601) : Foo2600 option =
        match foo with
        | Foo2601.Foo foo -> Some foo
        | Foo2601.Bar -> None
