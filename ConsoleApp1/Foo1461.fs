namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1461 =
    | Foo of Foo1460
    | Bar

[<RequireQualifiedAccess>]
module Foo1461 =
    let foo: Foo1461 = Foo1461.Foo Foo1460.foo

    let tryGetFoo (foo: Foo1461) : Foo1460 option =
        match foo with
        | Foo1461.Foo foo -> Some foo
        | Foo1461.Bar -> None
