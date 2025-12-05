namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8031 =
    | Foo of Foo8030
    | Bar

[<RequireQualifiedAccess>]
module Foo8031 =
    let foo: Foo8031 = Foo8031.Foo Foo8030.foo

    let tryGetFoo (foo: Foo8031) : Foo8030 option =
        match foo with
        | Foo8031.Foo foo -> Some foo
        | Foo8031.Bar -> None
