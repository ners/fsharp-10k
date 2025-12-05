namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1681 =
    | Foo of Foo1680
    | Bar

[<RequireQualifiedAccess>]
module Foo1681 =
    let foo: Foo1681 = Foo1681.Foo Foo1680.foo

    let tryGetFoo (foo: Foo1681) : Foo1680 option =
        match foo with
        | Foo1681.Foo foo -> Some foo
        | Foo1681.Bar -> None
