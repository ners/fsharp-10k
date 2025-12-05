namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1593 =
    | Foo of Foo1592
    | Bar

[<RequireQualifiedAccess>]
module Foo1593 =
    let foo: Foo1593 = Foo1593.Foo Foo1592.foo

    let tryGetFoo (foo: Foo1593) : Foo1592 option =
        match foo with
        | Foo1593.Foo foo -> Some foo
        | Foo1593.Bar -> None
