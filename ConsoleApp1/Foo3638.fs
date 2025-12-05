namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3638 =
    | Foo of Foo3637
    | Bar

[<RequireQualifiedAccess>]
module Foo3638 =
    let foo: Foo3638 = Foo3638.Foo Foo3637.foo

    let tryGetFoo (foo: Foo3638) : Foo3637 option =
        match foo with
        | Foo3638.Foo foo -> Some foo
        | Foo3638.Bar -> None
