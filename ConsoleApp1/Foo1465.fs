namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1465 =
    | Foo of Foo1464
    | Bar

[<RequireQualifiedAccess>]
module Foo1465 =
    let foo: Foo1465 = Foo1465.Foo Foo1464.foo

    let tryGetFoo (foo: Foo1465) : Foo1464 option =
        match foo with
        | Foo1465.Foo foo -> Some foo
        | Foo1465.Bar -> None
