namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1374 =
    | Foo of Foo1373
    | Bar

[<RequireQualifiedAccess>]
module Foo1374 =
    let foo: Foo1374 = Foo1374.Foo Foo1373.foo

    let tryGetFoo (foo: Foo1374) : Foo1373 option =
        match foo with
        | Foo1374.Foo foo -> Some foo
        | Foo1374.Bar -> None
