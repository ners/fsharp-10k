namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3880 =
    | Foo of Foo3879
    | Bar

[<RequireQualifiedAccess>]
module Foo3880 =
    let foo: Foo3880 = Foo3880.Foo Foo3879.foo

    let tryGetFoo (foo: Foo3880) : Foo3879 option =
        match foo with
        | Foo3880.Foo foo -> Some foo
        | Foo3880.Bar -> None
