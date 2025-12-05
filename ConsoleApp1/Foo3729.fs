namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3729 =
    | Foo of Foo3728
    | Bar

[<RequireQualifiedAccess>]
module Foo3729 =
    let foo: Foo3729 = Foo3729.Foo Foo3728.foo

    let tryGetFoo (foo: Foo3729) : Foo3728 option =
        match foo with
        | Foo3729.Foo foo -> Some foo
        | Foo3729.Bar -> None
