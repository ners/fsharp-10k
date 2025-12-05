namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1543 =
    | Foo of Foo1542
    | Bar

[<RequireQualifiedAccess>]
module Foo1543 =
    let foo: Foo1543 = Foo1543.Foo Foo1542.foo

    let tryGetFoo (foo: Foo1543) : Foo1542 option =
        match foo with
        | Foo1543.Foo foo -> Some foo
        | Foo1543.Bar -> None
