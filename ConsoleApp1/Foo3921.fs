namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3921 =
    | Foo of Foo3920
    | Bar

[<RequireQualifiedAccess>]
module Foo3921 =
    let foo: Foo3921 = Foo3921.Foo Foo3920.foo

    let tryGetFoo (foo: Foo3921) : Foo3920 option =
        match foo with
        | Foo3921.Foo foo -> Some foo
        | Foo3921.Bar -> None
