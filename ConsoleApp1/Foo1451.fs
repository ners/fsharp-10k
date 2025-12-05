namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1451 =
    | Foo of Foo1450
    | Bar

[<RequireQualifiedAccess>]
module Foo1451 =
    let foo: Foo1451 = Foo1451.Foo Foo1450.foo

    let tryGetFoo (foo: Foo1451) : Foo1450 option =
        match foo with
        | Foo1451.Foo foo -> Some foo
        | Foo1451.Bar -> None
