namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3406 =
    | Foo of Foo3405
    | Bar

[<RequireQualifiedAccess>]
module Foo3406 =
    let foo: Foo3406 = Foo3406.Foo Foo3405.foo

    let tryGetFoo (foo: Foo3406) : Foo3405 option =
        match foo with
        | Foo3406.Foo foo -> Some foo
        | Foo3406.Bar -> None
