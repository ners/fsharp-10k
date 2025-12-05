namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1246 =
    | Foo of Foo1245
    | Bar

[<RequireQualifiedAccess>]
module Foo1246 =
    let foo: Foo1246 = Foo1246.Foo Foo1245.foo

    let tryGetFoo (foo: Foo1246) : Foo1245 option =
        match foo with
        | Foo1246.Foo foo -> Some foo
        | Foo1246.Bar -> None
