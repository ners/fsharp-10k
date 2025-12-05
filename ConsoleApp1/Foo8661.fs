namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8661 =
    | Foo of Foo8660
    | Bar

[<RequireQualifiedAccess>]
module Foo8661 =
    let foo: Foo8661 = Foo8661.Foo Foo8660.foo

    let tryGetFoo (foo: Foo8661) : Foo8660 option =
        match foo with
        | Foo8661.Foo foo -> Some foo
        | Foo8661.Bar -> None
