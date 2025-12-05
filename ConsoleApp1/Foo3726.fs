namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3726 =
    | Foo of Foo3725
    | Bar

[<RequireQualifiedAccess>]
module Foo3726 =
    let foo: Foo3726 = Foo3726.Foo Foo3725.foo

    let tryGetFoo (foo: Foo3726) : Foo3725 option =
        match foo with
        | Foo3726.Foo foo -> Some foo
        | Foo3726.Bar -> None
