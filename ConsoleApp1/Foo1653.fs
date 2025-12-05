namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1653 =
    | Foo of Foo1652
    | Bar

[<RequireQualifiedAccess>]
module Foo1653 =
    let foo: Foo1653 = Foo1653.Foo Foo1652.foo

    let tryGetFoo (foo: Foo1653) : Foo1652 option =
        match foo with
        | Foo1653.Foo foo -> Some foo
        | Foo1653.Bar -> None
