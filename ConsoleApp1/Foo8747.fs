namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8747 =
    | Foo of Foo8746
    | Bar

[<RequireQualifiedAccess>]
module Foo8747 =
    let foo: Foo8747 = Foo8747.Foo Foo8746.foo

    let tryGetFoo (foo: Foo8747) : Foo8746 option =
        match foo with
        | Foo8747.Foo foo -> Some foo
        | Foo8747.Bar -> None
