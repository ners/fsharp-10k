namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3861 =
    | Foo of Foo3860
    | Bar

[<RequireQualifiedAccess>]
module Foo3861 =
    let foo: Foo3861 = Foo3861.Foo Foo3860.foo

    let tryGetFoo (foo: Foo3861) : Foo3860 option =
        match foo with
        | Foo3861.Foo foo -> Some foo
        | Foo3861.Bar -> None
