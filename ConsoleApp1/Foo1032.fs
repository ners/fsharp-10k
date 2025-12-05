namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1032 =
    | Foo of Foo1031
    | Bar

[<RequireQualifiedAccess>]
module Foo1032 =
    let foo: Foo1032 = Foo1032.Foo Foo1031.foo

    let tryGetFoo (foo: Foo1032) : Foo1031 option =
        match foo with
        | Foo1032.Foo foo -> Some foo
        | Foo1032.Bar -> None
