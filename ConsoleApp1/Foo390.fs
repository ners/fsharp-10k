namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo390 =
    | Foo of Foo389
    | Bar

[<RequireQualifiedAccess>]
module Foo390 =
    let foo: Foo390 = Foo390.Foo Foo389.foo

    let tryGetFoo (foo: Foo390) : Foo389 option =
        match foo with
        | Foo390.Foo foo -> Some foo
        | Foo390.Bar -> None
