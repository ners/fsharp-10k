namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3986 =
    | Foo of Foo3985
    | Bar

[<RequireQualifiedAccess>]
module Foo3986 =
    let foo: Foo3986 = Foo3986.Foo Foo3985.foo

    let tryGetFoo (foo: Foo3986) : Foo3985 option =
        match foo with
        | Foo3986.Foo foo -> Some foo
        | Foo3986.Bar -> None
