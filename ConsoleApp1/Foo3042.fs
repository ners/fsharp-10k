namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3042 =
    | Foo of Foo3041
    | Bar

[<RequireQualifiedAccess>]
module Foo3042 =
    let foo: Foo3042 = Foo3042.Foo Foo3041.foo

    let tryGetFoo (foo: Foo3042) : Foo3041 option =
        match foo with
        | Foo3042.Foo foo -> Some foo
        | Foo3042.Bar -> None
