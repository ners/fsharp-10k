namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1031 =
    | Foo of Foo1030
    | Bar

[<RequireQualifiedAccess>]
module Foo1031 =
    let foo: Foo1031 = Foo1031.Foo Foo1030.foo

    let tryGetFoo (foo: Foo1031) : Foo1030 option =
        match foo with
        | Foo1031.Foo foo -> Some foo
        | Foo1031.Bar -> None
