namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1048 =
    | Foo of Foo1047
    | Bar

[<RequireQualifiedAccess>]
module Foo1048 =
    let foo: Foo1048 = Foo1048.Foo Foo1047.foo

    let tryGetFoo (foo: Foo1048) : Foo1047 option =
        match foo with
        | Foo1048.Foo foo -> Some foo
        | Foo1048.Bar -> None
