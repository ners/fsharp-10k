namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3326 =
    | Foo of Foo3325
    | Bar

[<RequireQualifiedAccess>]
module Foo3326 =
    let foo: Foo3326 = Foo3326.Foo Foo3325.foo

    let tryGetFoo (foo: Foo3326) : Foo3325 option =
        match foo with
        | Foo3326.Foo foo -> Some foo
        | Foo3326.Bar -> None
