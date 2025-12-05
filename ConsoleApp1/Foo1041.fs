namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1041 =
    | Foo of Foo1040
    | Bar

[<RequireQualifiedAccess>]
module Foo1041 =
    let foo: Foo1041 = Foo1041.Foo Foo1040.foo

    let tryGetFoo (foo: Foo1041) : Foo1040 option =
        match foo with
        | Foo1041.Foo foo -> Some foo
        | Foo1041.Bar -> None
