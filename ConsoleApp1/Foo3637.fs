namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3637 =
    | Foo of Foo3636
    | Bar

[<RequireQualifiedAccess>]
module Foo3637 =
    let foo: Foo3637 = Foo3637.Foo Foo3636.foo

    let tryGetFoo (foo: Foo3637) : Foo3636 option =
        match foo with
        | Foo3637.Foo foo -> Some foo
        | Foo3637.Bar -> None
