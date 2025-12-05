namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3859 =
    | Foo of Foo3858
    | Bar

[<RequireQualifiedAccess>]
module Foo3859 =
    let foo: Foo3859 = Foo3859.Foo Foo3858.foo

    let tryGetFoo (foo: Foo3859) : Foo3858 option =
        match foo with
        | Foo3859.Foo foo -> Some foo
        | Foo3859.Bar -> None
