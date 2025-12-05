namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1160 =
    | Foo of Foo1159
    | Bar

[<RequireQualifiedAccess>]
module Foo1160 =
    let foo: Foo1160 = Foo1160.Foo Foo1159.foo

    let tryGetFoo (foo: Foo1160) : Foo1159 option =
        match foo with
        | Foo1160.Foo foo -> Some foo
        | Foo1160.Bar -> None
