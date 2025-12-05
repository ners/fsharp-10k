namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3147 =
    | Foo of Foo3146
    | Bar

[<RequireQualifiedAccess>]
module Foo3147 =
    let foo: Foo3147 = Foo3147.Foo Foo3146.foo

    let tryGetFoo (foo: Foo3147) : Foo3146 option =
        match foo with
        | Foo3147.Foo foo -> Some foo
        | Foo3147.Bar -> None
