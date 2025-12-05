namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1459 =
    | Foo of Foo1458
    | Bar

[<RequireQualifiedAccess>]
module Foo1459 =
    let foo: Foo1459 = Foo1459.Foo Foo1458.foo

    let tryGetFoo (foo: Foo1459) : Foo1458 option =
        match foo with
        | Foo1459.Foo foo -> Some foo
        | Foo1459.Bar -> None
