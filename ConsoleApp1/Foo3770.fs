namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3770 =
    | Foo of Foo3769
    | Bar

[<RequireQualifiedAccess>]
module Foo3770 =
    let foo: Foo3770 = Foo3770.Foo Foo3769.foo

    let tryGetFoo (foo: Foo3770) : Foo3769 option =
        match foo with
        | Foo3770.Foo foo -> Some foo
        | Foo3770.Bar -> None
