namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3769 =
    | Foo of Foo3768
    | Bar

[<RequireQualifiedAccess>]
module Foo3769 =
    let foo: Foo3769 = Foo3769.Foo Foo3768.foo

    let tryGetFoo (foo: Foo3769) : Foo3768 option =
        match foo with
        | Foo3769.Foo foo -> Some foo
        | Foo3769.Bar -> None
