namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2960 =
    | Foo of Foo2959
    | Bar

[<RequireQualifiedAccess>]
module Foo2960 =
    let foo: Foo2960 = Foo2960.Foo Foo2959.foo

    let tryGetFoo (foo: Foo2960) : Foo2959 option =
        match foo with
        | Foo2960.Foo foo -> Some foo
        | Foo2960.Bar -> None
