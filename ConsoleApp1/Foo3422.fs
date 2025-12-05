namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3422 =
    | Foo of Foo3421
    | Bar

[<RequireQualifiedAccess>]
module Foo3422 =
    let foo: Foo3422 = Foo3422.Foo Foo3421.foo

    let tryGetFoo (foo: Foo3422) : Foo3421 option =
        match foo with
        | Foo3422.Foo foo -> Some foo
        | Foo3422.Bar -> None
