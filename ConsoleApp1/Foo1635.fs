namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1635 =
    | Foo of Foo1634
    | Bar

[<RequireQualifiedAccess>]
module Foo1635 =
    let foo: Foo1635 = Foo1635.Foo Foo1634.foo

    let tryGetFoo (foo: Foo1635) : Foo1634 option =
        match foo with
        | Foo1635.Foo foo -> Some foo
        | Foo1635.Bar -> None
