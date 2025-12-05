namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2848 =
    | Foo of Foo2847
    | Bar

[<RequireQualifiedAccess>]
module Foo2848 =
    let foo: Foo2848 = Foo2848.Foo Foo2847.foo

    let tryGetFoo (foo: Foo2848) : Foo2847 option =
        match foo with
        | Foo2848.Foo foo -> Some foo
        | Foo2848.Bar -> None
