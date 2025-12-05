namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1436 =
    | Foo of Foo1435
    | Bar

[<RequireQualifiedAccess>]
module Foo1436 =
    let foo: Foo1436 = Foo1436.Foo Foo1435.foo

    let tryGetFoo (foo: Foo1436) : Foo1435 option =
        match foo with
        | Foo1436.Foo foo -> Some foo
        | Foo1436.Bar -> None
