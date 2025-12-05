namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1105 =
    | Foo of Foo1104
    | Bar

[<RequireQualifiedAccess>]
module Foo1105 =
    let foo: Foo1105 = Foo1105.Foo Foo1104.foo

    let tryGetFoo (foo: Foo1105) : Foo1104 option =
        match foo with
        | Foo1105.Foo foo -> Some foo
        | Foo1105.Bar -> None
