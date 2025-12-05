namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1001 =
    | Foo of Foo1000
    | Bar

[<RequireQualifiedAccess>]
module Foo1001 =
    let foo: Foo1001 = Foo1001.Foo Foo1000.foo

    let tryGetFoo (foo: Foo1001) : Foo1000 option =
        match foo with
        | Foo1001.Foo foo -> Some foo
        | Foo1001.Bar -> None
