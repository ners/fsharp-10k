namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1218 =
    | Foo of Foo1217
    | Bar

[<RequireQualifiedAccess>]
module Foo1218 =
    let foo: Foo1218 = Foo1218.Foo Foo1217.foo

    let tryGetFoo (foo: Foo1218) : Foo1217 option =
        match foo with
        | Foo1218.Foo foo -> Some foo
        | Foo1218.Bar -> None
