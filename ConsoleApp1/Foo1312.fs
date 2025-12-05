namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1312 =
    | Foo of Foo1311
    | Bar

[<RequireQualifiedAccess>]
module Foo1312 =
    let foo: Foo1312 = Foo1312.Foo Foo1311.foo

    let tryGetFoo (foo: Foo1312) : Foo1311 option =
        match foo with
        | Foo1312.Foo foo -> Some foo
        | Foo1312.Bar -> None
