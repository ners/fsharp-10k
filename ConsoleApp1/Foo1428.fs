namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1428 =
    | Foo of Foo1427
    | Bar

[<RequireQualifiedAccess>]
module Foo1428 =
    let foo: Foo1428 = Foo1428.Foo Foo1427.foo

    let tryGetFoo (foo: Foo1428) : Foo1427 option =
        match foo with
        | Foo1428.Foo foo -> Some foo
        | Foo1428.Bar -> None
