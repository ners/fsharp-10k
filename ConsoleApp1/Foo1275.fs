namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1275 =
    | Foo of Foo1274
    | Bar

[<RequireQualifiedAccess>]
module Foo1275 =
    let foo: Foo1275 = Foo1275.Foo Foo1274.foo

    let tryGetFoo (foo: Foo1275) : Foo1274 option =
        match foo with
        | Foo1275.Foo foo -> Some foo
        | Foo1275.Bar -> None
