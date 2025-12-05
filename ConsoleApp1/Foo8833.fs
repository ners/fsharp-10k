namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8833 =
    | Foo of Foo8832
    | Bar

[<RequireQualifiedAccess>]
module Foo8833 =
    let foo: Foo8833 = Foo8833.Foo Foo8832.foo

    let tryGetFoo (foo: Foo8833) : Foo8832 option =
        match foo with
        | Foo8833.Foo foo -> Some foo
        | Foo8833.Bar -> None
