namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1680 =
    | Foo of Foo1679
    | Bar

[<RequireQualifiedAccess>]
module Foo1680 =
    let foo: Foo1680 = Foo1680.Foo Foo1679.foo

    let tryGetFoo (foo: Foo1680) : Foo1679 option =
        match foo with
        | Foo1680.Foo foo -> Some foo
        | Foo1680.Bar -> None
