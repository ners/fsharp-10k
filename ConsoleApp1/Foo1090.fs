namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1090 =
    | Foo of Foo1089
    | Bar

[<RequireQualifiedAccess>]
module Foo1090 =
    let foo: Foo1090 = Foo1090.Foo Foo1089.foo

    let tryGetFoo (foo: Foo1090) : Foo1089 option =
        match foo with
        | Foo1090.Foo foo -> Some foo
        | Foo1090.Bar -> None
