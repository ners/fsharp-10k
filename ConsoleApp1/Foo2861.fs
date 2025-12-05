namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2861 =
    | Foo of Foo2860
    | Bar

[<RequireQualifiedAccess>]
module Foo2861 =
    let foo: Foo2861 = Foo2861.Foo Foo2860.foo

    let tryGetFoo (foo: Foo2861) : Foo2860 option =
        match foo with
        | Foo2861.Foo foo -> Some foo
        | Foo2861.Bar -> None
