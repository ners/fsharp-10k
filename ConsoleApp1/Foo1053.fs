namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1053 =
    | Foo of Foo1052
    | Bar

[<RequireQualifiedAccess>]
module Foo1053 =
    let foo: Foo1053 = Foo1053.Foo Foo1052.foo

    let tryGetFoo (foo: Foo1053) : Foo1052 option =
        match foo with
        | Foo1053.Foo foo -> Some foo
        | Foo1053.Bar -> None
