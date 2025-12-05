namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1209 =
    | Foo of Foo1208
    | Bar

[<RequireQualifiedAccess>]
module Foo1209 =
    let foo: Foo1209 = Foo1209.Foo Foo1208.foo

    let tryGetFoo (foo: Foo1209) : Foo1208 option =
        match foo with
        | Foo1209.Foo foo -> Some foo
        | Foo1209.Bar -> None
