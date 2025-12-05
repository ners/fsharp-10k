namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1000 =
    | Foo of Foo999
    | Bar

[<RequireQualifiedAccess>]
module Foo1000 =
    let foo: Foo1000 = Foo1000.Foo Foo999.foo

    let tryGetFoo (foo: Foo1000) : Foo999 option =
        match foo with
        | Foo1000.Foo foo -> Some foo
        | Foo1000.Bar -> None
