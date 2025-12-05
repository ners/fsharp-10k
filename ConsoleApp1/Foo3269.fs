namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3269 =
    | Foo of Foo3268
    | Bar

[<RequireQualifiedAccess>]
module Foo3269 =
    let foo: Foo3269 = Foo3269.Foo Foo3268.foo

    let tryGetFoo (foo: Foo3269) : Foo3268 option =
        match foo with
        | Foo3269.Foo foo -> Some foo
        | Foo3269.Bar -> None
