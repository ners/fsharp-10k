namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3715 =
    | Foo of Foo3714
    | Bar

[<RequireQualifiedAccess>]
module Foo3715 =
    let foo: Foo3715 = Foo3715.Foo Foo3714.foo

    let tryGetFoo (foo: Foo3715) : Foo3714 option =
        match foo with
        | Foo3715.Foo foo -> Some foo
        | Foo3715.Bar -> None
