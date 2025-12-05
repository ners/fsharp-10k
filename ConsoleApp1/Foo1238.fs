namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1238 =
    | Foo of Foo1237
    | Bar

[<RequireQualifiedAccess>]
module Foo1238 =
    let foo: Foo1238 = Foo1238.Foo Foo1237.foo

    let tryGetFoo (foo: Foo1238) : Foo1237 option =
        match foo with
        | Foo1238.Foo foo -> Some foo
        | Foo1238.Bar -> None
