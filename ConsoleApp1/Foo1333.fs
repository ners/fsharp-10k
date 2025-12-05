namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1333 =
    | Foo of Foo1332
    | Bar

[<RequireQualifiedAccess>]
module Foo1333 =
    let foo: Foo1333 = Foo1333.Foo Foo1332.foo

    let tryGetFoo (foo: Foo1333) : Foo1332 option =
        match foo with
        | Foo1333.Foo foo -> Some foo
        | Foo1333.Bar -> None
