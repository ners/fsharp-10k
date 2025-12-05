namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2263 =
    | Foo of Foo2262
    | Bar

[<RequireQualifiedAccess>]
module Foo2263 =
    let foo: Foo2263 = Foo2263.Foo Foo2262.foo

    let tryGetFoo (foo: Foo2263) : Foo2262 option =
        match foo with
        | Foo2263.Foo foo -> Some foo
        | Foo2263.Bar -> None
