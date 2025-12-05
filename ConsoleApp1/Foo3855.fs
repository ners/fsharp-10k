namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3855 =
    | Foo of Foo3854
    | Bar

[<RequireQualifiedAccess>]
module Foo3855 =
    let foo: Foo3855 = Foo3855.Foo Foo3854.foo

    let tryGetFoo (foo: Foo3855) : Foo3854 option =
        match foo with
        | Foo3855.Foo foo -> Some foo
        | Foo3855.Bar -> None
