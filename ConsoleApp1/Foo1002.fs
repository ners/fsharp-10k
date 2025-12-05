namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1002 =
    | Foo of Foo1001
    | Bar

[<RequireQualifiedAccess>]
module Foo1002 =
    let foo: Foo1002 = Foo1002.Foo Foo1001.foo

    let tryGetFoo (foo: Foo1002) : Foo1001 option =
        match foo with
        | Foo1002.Foo foo -> Some foo
        | Foo1002.Bar -> None
