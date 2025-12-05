namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1341 =
    | Foo of Foo1340
    | Bar

[<RequireQualifiedAccess>]
module Foo1341 =
    let foo: Foo1341 = Foo1341.Foo Foo1340.foo

    let tryGetFoo (foo: Foo1341) : Foo1340 option =
        match foo with
        | Foo1341.Foo foo -> Some foo
        | Foo1341.Bar -> None
