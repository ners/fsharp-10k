namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1380 =
    | Foo of Foo1379
    | Bar

[<RequireQualifiedAccess>]
module Foo1380 =
    let foo: Foo1380 = Foo1380.Foo Foo1379.foo

    let tryGetFoo (foo: Foo1380) : Foo1379 option =
        match foo with
        | Foo1380.Foo foo -> Some foo
        | Foo1380.Bar -> None
