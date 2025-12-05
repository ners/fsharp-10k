namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3775 =
    | Foo of Foo3774
    | Bar

[<RequireQualifiedAccess>]
module Foo3775 =
    let foo: Foo3775 = Foo3775.Foo Foo3774.foo

    let tryGetFoo (foo: Foo3775) : Foo3774 option =
        match foo with
        | Foo3775.Foo foo -> Some foo
        | Foo3775.Bar -> None
