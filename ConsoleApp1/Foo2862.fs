namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2862 =
    | Foo of Foo2861
    | Bar

[<RequireQualifiedAccess>]
module Foo2862 =
    let foo: Foo2862 = Foo2862.Foo Foo2861.foo

    let tryGetFoo (foo: Foo2862) : Foo2861 option =
        match foo with
        | Foo2862.Foo foo -> Some foo
        | Foo2862.Bar -> None
