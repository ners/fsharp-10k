namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1317 =
    | Foo of Foo1316
    | Bar

[<RequireQualifiedAccess>]
module Foo1317 =
    let foo: Foo1317 = Foo1317.Foo Foo1316.foo

    let tryGetFoo (foo: Foo1317) : Foo1316 option =
        match foo with
        | Foo1317.Foo foo -> Some foo
        | Foo1317.Bar -> None
