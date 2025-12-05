namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3039 =
    | Foo of Foo3038
    | Bar

[<RequireQualifiedAccess>]
module Foo3039 =
    let foo: Foo3039 = Foo3039.Foo Foo3038.foo

    let tryGetFoo (foo: Foo3039) : Foo3038 option =
        match foo with
        | Foo3039.Foo foo -> Some foo
        | Foo3039.Bar -> None
