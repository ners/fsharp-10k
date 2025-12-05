namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1158 =
    | Foo of Foo1157
    | Bar

[<RequireQualifiedAccess>]
module Foo1158 =
    let foo: Foo1158 = Foo1158.Foo Foo1157.foo

    let tryGetFoo (foo: Foo1158) : Foo1157 option =
        match foo with
        | Foo1158.Foo foo -> Some foo
        | Foo1158.Bar -> None
