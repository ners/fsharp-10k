namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1506 =
    | Foo of Foo1505
    | Bar

[<RequireQualifiedAccess>]
module Foo1506 =
    let foo: Foo1506 = Foo1506.Foo Foo1505.foo

    let tryGetFoo (foo: Foo1506) : Foo1505 option =
        match foo with
        | Foo1506.Foo foo -> Some foo
        | Foo1506.Bar -> None
