namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1359 =
    | Foo of Foo1358
    | Bar

[<RequireQualifiedAccess>]
module Foo1359 =
    let foo: Foo1359 = Foo1359.Foo Foo1358.foo

    let tryGetFoo (foo: Foo1359) : Foo1358 option =
        match foo with
        | Foo1359.Foo foo -> Some foo
        | Foo1359.Bar -> None
