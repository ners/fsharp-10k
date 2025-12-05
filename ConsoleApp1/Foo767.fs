namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo767 =
    | Foo of Foo766
    | Bar

[<RequireQualifiedAccess>]
module Foo767 =
    let foo: Foo767 = Foo767.Foo Foo766.foo

    let tryGetFoo (foo: Foo767) : Foo766 option =
        match foo with
        | Foo767.Foo foo -> Some foo
        | Foo767.Bar -> None
