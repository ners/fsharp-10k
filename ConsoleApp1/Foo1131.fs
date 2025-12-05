namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1131 =
    | Foo of Foo1130
    | Bar

[<RequireQualifiedAccess>]
module Foo1131 =
    let foo: Foo1131 = Foo1131.Foo Foo1130.foo

    let tryGetFoo (foo: Foo1131) : Foo1130 option =
        match foo with
        | Foo1131.Foo foo -> Some foo
        | Foo1131.Bar -> None
