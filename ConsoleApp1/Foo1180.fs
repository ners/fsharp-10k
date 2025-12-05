namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1180 =
    | Foo of Foo1179
    | Bar

[<RequireQualifiedAccess>]
module Foo1180 =
    let foo: Foo1180 = Foo1180.Foo Foo1179.foo

    let tryGetFoo (foo: Foo1180) : Foo1179 option =
        match foo with
        | Foo1180.Foo foo -> Some foo
        | Foo1180.Bar -> None
