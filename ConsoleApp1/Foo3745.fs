namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3745 =
    | Foo of Foo3744
    | Bar

[<RequireQualifiedAccess>]
module Foo3745 =
    let foo: Foo3745 = Foo3745.Foo Foo3744.foo

    let tryGetFoo (foo: Foo3745) : Foo3744 option =
        match foo with
        | Foo3745.Foo foo -> Some foo
        | Foo3745.Bar -> None
