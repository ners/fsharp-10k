namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3920 =
    | Foo of Foo3919
    | Bar

[<RequireQualifiedAccess>]
module Foo3920 =
    let foo: Foo3920 = Foo3920.Foo Foo3919.foo

    let tryGetFoo (foo: Foo3920) : Foo3919 option =
        match foo with
        | Foo3920.Foo foo -> Some foo
        | Foo3920.Bar -> None
