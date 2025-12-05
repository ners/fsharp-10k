namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1456 =
    | Foo of Foo1455
    | Bar

[<RequireQualifiedAccess>]
module Foo1456 =
    let foo: Foo1456 = Foo1456.Foo Foo1455.foo

    let tryGetFoo (foo: Foo1456) : Foo1455 option =
        match foo with
        | Foo1456.Foo foo -> Some foo
        | Foo1456.Bar -> None
