namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8462 =
    | Foo of Foo8461
    | Bar

[<RequireQualifiedAccess>]
module Foo8462 =
    let foo: Foo8462 = Foo8462.Foo Foo8461.foo

    let tryGetFoo (foo: Foo8462) : Foo8461 option =
        match foo with
        | Foo8462.Foo foo -> Some foo
        | Foo8462.Bar -> None
