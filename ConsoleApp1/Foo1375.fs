namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1375 =
    | Foo of Foo1374
    | Bar

[<RequireQualifiedAccess>]
module Foo1375 =
    let foo: Foo1375 = Foo1375.Foo Foo1374.foo

    let tryGetFoo (foo: Foo1375) : Foo1374 option =
        match foo with
        | Foo1375.Foo foo -> Some foo
        | Foo1375.Bar -> None
