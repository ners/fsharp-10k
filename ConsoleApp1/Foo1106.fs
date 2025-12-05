namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1106 =
    | Foo of Foo1105
    | Bar

[<RequireQualifiedAccess>]
module Foo1106 =
    let foo: Foo1106 = Foo1106.Foo Foo1105.foo

    let tryGetFoo (foo: Foo1106) : Foo1105 option =
        match foo with
        | Foo1106.Foo foo -> Some foo
        | Foo1106.Bar -> None
