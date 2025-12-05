namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3017 =
    | Foo of Foo3016
    | Bar

[<RequireQualifiedAccess>]
module Foo3017 =
    let foo: Foo3017 = Foo3017.Foo Foo3016.foo

    let tryGetFoo (foo: Foo3017) : Foo3016 option =
        match foo with
        | Foo3017.Foo foo -> Some foo
        | Foo3017.Bar -> None
