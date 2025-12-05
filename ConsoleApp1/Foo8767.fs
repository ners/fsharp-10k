namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8767 =
    | Foo of Foo8766
    | Bar

[<RequireQualifiedAccess>]
module Foo8767 =
    let foo: Foo8767 = Foo8767.Foo Foo8766.foo

    let tryGetFoo (foo: Foo8767) : Foo8766 option =
        match foo with
        | Foo8767.Foo foo -> Some foo
        | Foo8767.Bar -> None
