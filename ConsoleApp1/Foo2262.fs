namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2262 =
    | Foo of Foo2261
    | Bar

[<RequireQualifiedAccess>]
module Foo2262 =
    let foo: Foo2262 = Foo2262.Foo Foo2261.foo

    let tryGetFoo (foo: Foo2262) : Foo2261 option =
        match foo with
        | Foo2262.Foo foo -> Some foo
        | Foo2262.Bar -> None
