namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1229 =
    | Foo of Foo1228
    | Bar

[<RequireQualifiedAccess>]
module Foo1229 =
    let foo: Foo1229 = Foo1229.Foo Foo1228.foo

    let tryGetFoo (foo: Foo1229) : Foo1228 option =
        match foo with
        | Foo1229.Foo foo -> Some foo
        | Foo1229.Bar -> None
