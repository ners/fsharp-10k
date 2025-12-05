namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1004 =
    | Foo of Foo1003
    | Bar

[<RequireQualifiedAccess>]
module Foo1004 =
    let foo: Foo1004 = Foo1004.Foo Foo1003.foo

    let tryGetFoo (foo: Foo1004) : Foo1003 option =
        match foo with
        | Foo1004.Foo foo -> Some foo
        | Foo1004.Bar -> None
