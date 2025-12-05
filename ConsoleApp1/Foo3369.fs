namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3369 =
    | Foo of Foo3368
    | Bar

[<RequireQualifiedAccess>]
module Foo3369 =
    let foo: Foo3369 = Foo3369.Foo Foo3368.foo

    let tryGetFoo (foo: Foo3369) : Foo3368 option =
        match foo with
        | Foo3369.Foo foo -> Some foo
        | Foo3369.Bar -> None
