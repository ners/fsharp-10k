namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1340 =
    | Foo of Foo1339
    | Bar

[<RequireQualifiedAccess>]
module Foo1340 =
    let foo: Foo1340 = Foo1340.Foo Foo1339.foo

    let tryGetFoo (foo: Foo1340) : Foo1339 option =
        match foo with
        | Foo1340.Foo foo -> Some foo
        | Foo1340.Bar -> None
