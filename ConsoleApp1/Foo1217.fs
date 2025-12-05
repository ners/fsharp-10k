namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1217 =
    | Foo of Foo1216
    | Bar

[<RequireQualifiedAccess>]
module Foo1217 =
    let foo: Foo1217 = Foo1217.Foo Foo1216.foo

    let tryGetFoo (foo: Foo1217) : Foo1216 option =
        match foo with
        | Foo1217.Foo foo -> Some foo
        | Foo1217.Bar -> None
