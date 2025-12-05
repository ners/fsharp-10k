namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1431 =
    | Foo of Foo1430
    | Bar

[<RequireQualifiedAccess>]
module Foo1431 =
    let foo: Foo1431 = Foo1431.Foo Foo1430.foo

    let tryGetFoo (foo: Foo1431) : Foo1430 option =
        match foo with
        | Foo1431.Foo foo -> Some foo
        | Foo1431.Bar -> None
