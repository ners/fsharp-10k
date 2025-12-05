namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3842 =
    | Foo of Foo3841
    | Bar

[<RequireQualifiedAccess>]
module Foo3842 =
    let foo: Foo3842 = Foo3842.Foo Foo3841.foo

    let tryGetFoo (foo: Foo3842) : Foo3841 option =
        match foo with
        | Foo3842.Foo foo -> Some foo
        | Foo3842.Bar -> None
