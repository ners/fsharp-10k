namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8261 =
    | Foo of Foo8260
    | Bar

[<RequireQualifiedAccess>]
module Foo8261 =
    let foo: Foo8261 = Foo8261.Foo Foo8260.foo

    let tryGetFoo (foo: Foo8261) : Foo8260 option =
        match foo with
        | Foo8261.Foo foo -> Some foo
        | Foo8261.Bar -> None
