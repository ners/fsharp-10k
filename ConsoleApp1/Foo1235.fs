namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1235 =
    | Foo of Foo1234
    | Bar

[<RequireQualifiedAccess>]
module Foo1235 =
    let foo: Foo1235 = Foo1235.Foo Foo1234.foo

    let tryGetFoo (foo: Foo1235) : Foo1234 option =
        match foo with
        | Foo1235.Foo foo -> Some foo
        | Foo1235.Bar -> None
