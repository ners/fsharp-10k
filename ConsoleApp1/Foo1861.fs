namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1861 =
    | Foo of Foo1860
    | Bar

[<RequireQualifiedAccess>]
module Foo1861 =
    let foo: Foo1861 = Foo1861.Foo Foo1860.foo

    let tryGetFoo (foo: Foo1861) : Foo1860 option =
        match foo with
        | Foo1861.Foo foo -> Some foo
        | Foo1861.Bar -> None
