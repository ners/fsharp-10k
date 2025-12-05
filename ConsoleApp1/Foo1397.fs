namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1397 =
    | Foo of Foo1396
    | Bar

[<RequireQualifiedAccess>]
module Foo1397 =
    let foo: Foo1397 = Foo1397.Foo Foo1396.foo

    let tryGetFoo (foo: Foo1397) : Foo1396 option =
        match foo with
        | Foo1397.Foo foo -> Some foo
        | Foo1397.Bar -> None
