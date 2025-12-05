namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2370 =
    | Foo of Foo2369
    | Bar

[<RequireQualifiedAccess>]
module Foo2370 =
    let foo: Foo2370 = Foo2370.Foo Foo2369.foo

    let tryGetFoo (foo: Foo2370) : Foo2369 option =
        match foo with
        | Foo2370.Foo foo -> Some foo
        | Foo2370.Bar -> None
