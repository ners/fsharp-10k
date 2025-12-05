namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1313 =
    | Foo of Foo1312
    | Bar

[<RequireQualifiedAccess>]
module Foo1313 =
    let foo: Foo1313 = Foo1313.Foo Foo1312.foo

    let tryGetFoo (foo: Foo1313) : Foo1312 option =
        match foo with
        | Foo1313.Foo foo -> Some foo
        | Foo1313.Bar -> None
