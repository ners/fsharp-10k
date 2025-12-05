namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3019 =
    | Foo of Foo3018
    | Bar

[<RequireQualifiedAccess>]
module Foo3019 =
    let foo: Foo3019 = Foo3019.Foo Foo3018.foo

    let tryGetFoo (foo: Foo3019) : Foo3018 option =
        match foo with
        | Foo3019.Foo foo -> Some foo
        | Foo3019.Bar -> None
