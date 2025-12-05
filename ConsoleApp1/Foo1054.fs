namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1054 =
    | Foo of Foo1053
    | Bar

[<RequireQualifiedAccess>]
module Foo1054 =
    let foo: Foo1054 = Foo1054.Foo Foo1053.foo

    let tryGetFoo (foo: Foo1054) : Foo1053 option =
        match foo with
        | Foo1054.Foo foo -> Some foo
        | Foo1054.Bar -> None
