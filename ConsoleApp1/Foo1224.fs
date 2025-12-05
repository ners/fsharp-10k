namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1224 =
    | Foo of Foo1223
    | Bar

[<RequireQualifiedAccess>]
module Foo1224 =
    let foo: Foo1224 = Foo1224.Foo Foo1223.foo

    let tryGetFoo (foo: Foo1224) : Foo1223 option =
        match foo with
        | Foo1224.Foo foo -> Some foo
        | Foo1224.Bar -> None
