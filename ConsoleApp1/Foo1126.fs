namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1126 =
    | Foo of Foo1125
    | Bar

[<RequireQualifiedAccess>]
module Foo1126 =
    let foo: Foo1126 = Foo1126.Foo Foo1125.foo

    let tryGetFoo (foo: Foo1126) : Foo1125 option =
        match foo with
        | Foo1126.Foo foo -> Some foo
        | Foo1126.Bar -> None
