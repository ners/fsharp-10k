namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3809 =
    | Foo of Foo3808
    | Bar

[<RequireQualifiedAccess>]
module Foo3809 =
    let foo: Foo3809 = Foo3809.Foo Foo3808.foo

    let tryGetFoo (foo: Foo3809) : Foo3808 option =
        match foo with
        | Foo3809.Foo foo -> Some foo
        | Foo3809.Bar -> None
