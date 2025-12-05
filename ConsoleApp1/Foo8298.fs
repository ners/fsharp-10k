namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8298 =
    | Foo of Foo8297
    | Bar

[<RequireQualifiedAccess>]
module Foo8298 =
    let foo: Foo8298 = Foo8298.Foo Foo8297.foo

    let tryGetFoo (foo: Foo8298) : Foo8297 option =
        match foo with
        | Foo8298.Foo foo -> Some foo
        | Foo8298.Bar -> None
