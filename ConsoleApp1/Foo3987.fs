namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3987 =
    | Foo of Foo3986
    | Bar

[<RequireQualifiedAccess>]
module Foo3987 =
    let foo: Foo3987 = Foo3987.Foo Foo3986.foo

    let tryGetFoo (foo: Foo3987) : Foo3986 option =
        match foo with
        | Foo3987.Foo foo -> Some foo
        | Foo3987.Bar -> None
