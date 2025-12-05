namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3845 =
    | Foo of Foo3844
    | Bar

[<RequireQualifiedAccess>]
module Foo3845 =
    let foo: Foo3845 = Foo3845.Foo Foo3844.foo

    let tryGetFoo (foo: Foo3845) : Foo3844 option =
        match foo with
        | Foo3845.Foo foo -> Some foo
        | Foo3845.Bar -> None
