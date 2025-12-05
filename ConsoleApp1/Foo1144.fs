namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1144 =
    | Foo of Foo1143
    | Bar

[<RequireQualifiedAccess>]
module Foo1144 =
    let foo: Foo1144 = Foo1144.Foo Foo1143.foo

    let tryGetFoo (foo: Foo1144) : Foo1143 option =
        match foo with
        | Foo1144.Foo foo -> Some foo
        | Foo1144.Bar -> None
