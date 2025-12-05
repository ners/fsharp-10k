namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1095 =
    | Foo of Foo1094
    | Bar

[<RequireQualifiedAccess>]
module Foo1095 =
    let foo: Foo1095 = Foo1095.Foo Foo1094.foo

    let tryGetFoo (foo: Foo1095) : Foo1094 option =
        match foo with
        | Foo1095.Foo foo -> Some foo
        | Foo1095.Bar -> None
