namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1086 =
    | Foo of Foo1085
    | Bar

[<RequireQualifiedAccess>]
module Foo1086 =
    let foo: Foo1086 = Foo1086.Foo Foo1085.foo

    let tryGetFoo (foo: Foo1086) : Foo1085 option =
        match foo with
        | Foo1086.Foo foo -> Some foo
        | Foo1086.Bar -> None
