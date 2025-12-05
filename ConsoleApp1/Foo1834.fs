namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1834 =
    | Foo of Foo1833
    | Bar

[<RequireQualifiedAccess>]
module Foo1834 =
    let foo: Foo1834 = Foo1834.Foo Foo1833.foo

    let tryGetFoo (foo: Foo1834) : Foo1833 option =
        match foo with
        | Foo1834.Foo foo -> Some foo
        | Foo1834.Bar -> None
