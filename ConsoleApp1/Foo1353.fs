namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1353 =
    | Foo of Foo1352
    | Bar

[<RequireQualifiedAccess>]
module Foo1353 =
    let foo: Foo1353 = Foo1353.Foo Foo1352.foo

    let tryGetFoo (foo: Foo1353) : Foo1352 option =
        match foo with
        | Foo1353.Foo foo -> Some foo
        | Foo1353.Bar -> None
