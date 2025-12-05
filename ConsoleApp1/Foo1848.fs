namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1848 =
    | Foo of Foo1847
    | Bar

[<RequireQualifiedAccess>]
module Foo1848 =
    let foo: Foo1848 = Foo1848.Foo Foo1847.foo

    let tryGetFoo (foo: Foo1848) : Foo1847 option =
        match foo with
        | Foo1848.Foo foo -> Some foo
        | Foo1848.Bar -> None
