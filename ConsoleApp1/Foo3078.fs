namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3078 =
    | Foo of Foo3077
    | Bar

[<RequireQualifiedAccess>]
module Foo3078 =
    let foo: Foo3078 = Foo3078.Foo Foo3077.foo

    let tryGetFoo (foo: Foo3078) : Foo3077 option =
        match foo with
        | Foo3078.Foo foo -> Some foo
        | Foo3078.Bar -> None
