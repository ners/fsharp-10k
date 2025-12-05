namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3647 =
    | Foo of Foo3646
    | Bar

[<RequireQualifiedAccess>]
module Foo3647 =
    let foo: Foo3647 = Foo3647.Foo Foo3646.foo

    let tryGetFoo (foo: Foo3647) : Foo3646 option =
        match foo with
        | Foo3647.Foo foo -> Some foo
        | Foo3647.Bar -> None
