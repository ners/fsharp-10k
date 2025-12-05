namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1247 =
    | Foo of Foo1246
    | Bar

[<RequireQualifiedAccess>]
module Foo1247 =
    let foo: Foo1247 = Foo1247.Foo Foo1246.foo

    let tryGetFoo (foo: Foo1247) : Foo1246 option =
        match foo with
        | Foo1247.Foo foo -> Some foo
        | Foo1247.Bar -> None
