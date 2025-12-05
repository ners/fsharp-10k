namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1532 =
    | Foo of Foo1531
    | Bar

[<RequireQualifiedAccess>]
module Foo1532 =
    let foo: Foo1532 = Foo1532.Foo Foo1531.foo

    let tryGetFoo (foo: Foo1532) : Foo1531 option =
        match foo with
        | Foo1532.Foo foo -> Some foo
        | Foo1532.Bar -> None
