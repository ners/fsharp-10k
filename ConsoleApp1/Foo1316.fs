namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1316 =
    | Foo of Foo1315
    | Bar

[<RequireQualifiedAccess>]
module Foo1316 =
    let foo: Foo1316 = Foo1316.Foo Foo1315.foo

    let tryGetFoo (foo: Foo1316) : Foo1315 option =
        match foo with
        | Foo1316.Foo foo -> Some foo
        | Foo1316.Bar -> None
