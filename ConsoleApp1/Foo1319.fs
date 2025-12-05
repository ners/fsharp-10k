namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1319 =
    | Foo of Foo1318
    | Bar

[<RequireQualifiedAccess>]
module Foo1319 =
    let foo: Foo1319 = Foo1319.Foo Foo1318.foo

    let tryGetFoo (foo: Foo1319) : Foo1318 option =
        match foo with
        | Foo1319.Foo foo -> Some foo
        | Foo1319.Bar -> None
