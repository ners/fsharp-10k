namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3977 =
    | Foo of Foo3976
    | Bar

[<RequireQualifiedAccess>]
module Foo3977 =
    let foo: Foo3977 = Foo3977.Foo Foo3976.foo

    let tryGetFoo (foo: Foo3977) : Foo3976 option =
        match foo with
        | Foo3977.Foo foo -> Some foo
        | Foo3977.Bar -> None
