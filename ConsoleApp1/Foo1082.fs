namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1082 =
    | Foo of Foo1081
    | Bar

[<RequireQualifiedAccess>]
module Foo1082 =
    let foo: Foo1082 = Foo1082.Foo Foo1081.foo

    let tryGetFoo (foo: Foo1082) : Foo1081 option =
        match foo with
        | Foo1082.Foo foo -> Some foo
        | Foo1082.Bar -> None
