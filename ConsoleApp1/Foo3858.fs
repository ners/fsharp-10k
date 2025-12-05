namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3858 =
    | Foo of Foo3857
    | Bar

[<RequireQualifiedAccess>]
module Foo3858 =
    let foo: Foo3858 = Foo3858.Foo Foo3857.foo

    let tryGetFoo (foo: Foo3858) : Foo3857 option =
        match foo with
        | Foo3858.Foo foo -> Some foo
        | Foo3858.Bar -> None
