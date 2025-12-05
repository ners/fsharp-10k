namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1487 =
    | Foo of Foo1486
    | Bar

[<RequireQualifiedAccess>]
module Foo1487 =
    let foo: Foo1487 = Foo1487.Foo Foo1486.foo

    let tryGetFoo (foo: Foo1487) : Foo1486 option =
        match foo with
        | Foo1487.Foo foo -> Some foo
        | Foo1487.Bar -> None
