namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3595 =
    | Foo of Foo3594
    | Bar

[<RequireQualifiedAccess>]
module Foo3595 =
    let foo: Foo3595 = Foo3595.Foo Foo3594.foo

    let tryGetFoo (foo: Foo3595) : Foo3594 option =
        match foo with
        | Foo3595.Foo foo -> Some foo
        | Foo3595.Bar -> None
