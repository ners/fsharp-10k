namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1042 =
    | Foo of Foo1041
    | Bar

[<RequireQualifiedAccess>]
module Foo1042 =
    let foo: Foo1042 = Foo1042.Foo Foo1041.foo

    let tryGetFoo (foo: Foo1042) : Foo1041 option =
        match foo with
        | Foo1042.Foo foo -> Some foo
        | Foo1042.Bar -> None
