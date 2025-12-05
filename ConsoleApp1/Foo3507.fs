namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3507 =
    | Foo of Foo3506
    | Bar

[<RequireQualifiedAccess>]
module Foo3507 =
    let foo: Foo3507 = Foo3507.Foo Foo3506.foo

    let tryGetFoo (foo: Foo3507) : Foo3506 option =
        match foo with
        | Foo3507.Foo foo -> Some foo
        | Foo3507.Bar -> None
