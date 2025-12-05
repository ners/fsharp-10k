namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1265 =
    | Foo of Foo1264
    | Bar

[<RequireQualifiedAccess>]
module Foo1265 =
    let foo: Foo1265 = Foo1265.Foo Foo1264.foo

    let tryGetFoo (foo: Foo1265) : Foo1264 option =
        match foo with
        | Foo1265.Foo foo -> Some foo
        | Foo1265.Bar -> None
