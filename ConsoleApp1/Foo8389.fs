namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8389 =
    | Foo of Foo8388
    | Bar

[<RequireQualifiedAccess>]
module Foo8389 =
    let foo: Foo8389 = Foo8389.Foo Foo8388.foo

    let tryGetFoo (foo: Foo8389) : Foo8388 option =
        match foo with
        | Foo8389.Foo foo -> Some foo
        | Foo8389.Bar -> None
