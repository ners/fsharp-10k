namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1516 =
    | Foo of Foo1515
    | Bar

[<RequireQualifiedAccess>]
module Foo1516 =
    let foo: Foo1516 = Foo1516.Foo Foo1515.foo

    let tryGetFoo (foo: Foo1516) : Foo1515 option =
        match foo with
        | Foo1516.Foo foo -> Some foo
        | Foo1516.Bar -> None
