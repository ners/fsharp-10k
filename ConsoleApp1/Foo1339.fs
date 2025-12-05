namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1339 =
    | Foo of Foo1338
    | Bar

[<RequireQualifiedAccess>]
module Foo1339 =
    let foo: Foo1339 = Foo1339.Foo Foo1338.foo

    let tryGetFoo (foo: Foo1339) : Foo1338 option =
        match foo with
        | Foo1339.Foo foo -> Some foo
        | Foo1339.Bar -> None
