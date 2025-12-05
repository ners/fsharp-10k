namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3649 =
    | Foo of Foo3648
    | Bar

[<RequireQualifiedAccess>]
module Foo3649 =
    let foo: Foo3649 = Foo3649.Foo Foo3648.foo

    let tryGetFoo (foo: Foo3649) : Foo3648 option =
        match foo with
        | Foo3649.Foo foo -> Some foo
        | Foo3649.Bar -> None
