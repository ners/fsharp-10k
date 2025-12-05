namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1360 =
    | Foo of Foo1359
    | Bar

[<RequireQualifiedAccess>]
module Foo1360 =
    let foo: Foo1360 = Foo1360.Foo Foo1359.foo

    let tryGetFoo (foo: Foo1360) : Foo1359 option =
        match foo with
        | Foo1360.Foo foo -> Some foo
        | Foo1360.Bar -> None
