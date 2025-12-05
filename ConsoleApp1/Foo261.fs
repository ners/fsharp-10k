namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo261 =
    | Foo of Foo260
    | Bar

[<RequireQualifiedAccess>]
module Foo261 =
    let foo: Foo261 = Foo261.Foo Foo260.foo

    let tryGetFoo (foo: Foo261) : Foo260 option =
        match foo with
        | Foo261.Foo foo -> Some foo
        | Foo261.Bar -> None
