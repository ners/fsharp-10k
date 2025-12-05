namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3823 =
    | Foo of Foo3822
    | Bar

[<RequireQualifiedAccess>]
module Foo3823 =
    let foo: Foo3823 = Foo3823.Foo Foo3822.foo

    let tryGetFoo (foo: Foo3823) : Foo3822 option =
        match foo with
        | Foo3823.Foo foo -> Some foo
        | Foo3823.Bar -> None
