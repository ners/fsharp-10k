namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1061 =
    | Foo of Foo1060
    | Bar

[<RequireQualifiedAccess>]
module Foo1061 =
    let foo: Foo1061 = Foo1061.Foo Foo1060.foo

    let tryGetFoo (foo: Foo1061) : Foo1060 option =
        match foo with
        | Foo1061.Foo foo -> Some foo
        | Foo1061.Bar -> None
