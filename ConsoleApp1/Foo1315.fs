namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1315 =
    | Foo of Foo1314
    | Bar

[<RequireQualifiedAccess>]
module Foo1315 =
    let foo: Foo1315 = Foo1315.Foo Foo1314.foo

    let tryGetFoo (foo: Foo1315) : Foo1314 option =
        match foo with
        | Foo1315.Foo foo -> Some foo
        | Foo1315.Bar -> None
