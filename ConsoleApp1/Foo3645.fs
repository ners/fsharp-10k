namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3645 =
    | Foo of Foo3644
    | Bar

[<RequireQualifiedAccess>]
module Foo3645 =
    let foo: Foo3645 = Foo3645.Foo Foo3644.foo

    let tryGetFoo (foo: Foo3645) : Foo3644 option =
        match foo with
        | Foo3645.Foo foo -> Some foo
        | Foo3645.Bar -> None
