namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1412 =
    | Foo of Foo1411
    | Bar

[<RequireQualifiedAccess>]
module Foo1412 =
    let foo: Foo1412 = Foo1412.Foo Foo1411.foo

    let tryGetFoo (foo: Foo1412) : Foo1411 option =
        match foo with
        | Foo1412.Foo foo -> Some foo
        | Foo1412.Bar -> None
