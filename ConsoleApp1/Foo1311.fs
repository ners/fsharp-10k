namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1311 =
    | Foo of Foo1310
    | Bar

[<RequireQualifiedAccess>]
module Foo1311 =
    let foo: Foo1311 = Foo1311.Foo Foo1310.foo

    let tryGetFoo (foo: Foo1311) : Foo1310 option =
        match foo with
        | Foo1311.Foo foo -> Some foo
        | Foo1311.Bar -> None
