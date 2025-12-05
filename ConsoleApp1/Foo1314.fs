namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1314 =
    | Foo of Foo1313
    | Bar

[<RequireQualifiedAccess>]
module Foo1314 =
    let foo: Foo1314 = Foo1314.Foo Foo1313.foo

    let tryGetFoo (foo: Foo1314) : Foo1313 option =
        match foo with
        | Foo1314.Foo foo -> Some foo
        | Foo1314.Bar -> None
