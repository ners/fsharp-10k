namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3885 =
    | Foo of Foo3884
    | Bar

[<RequireQualifiedAccess>]
module Foo3885 =
    let foo: Foo3885 = Foo3885.Foo Foo3884.foo

    let tryGetFoo (foo: Foo3885) : Foo3884 option =
        match foo with
        | Foo3885.Foo foo -> Some foo
        | Foo3885.Bar -> None
