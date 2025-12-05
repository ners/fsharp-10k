namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2329 =
    | Foo of Foo2328
    | Bar

[<RequireQualifiedAccess>]
module Foo2329 =
    let foo: Foo2329 = Foo2329.Foo Foo2328.foo

    let tryGetFoo (foo: Foo2329) : Foo2328 option =
        match foo with
        | Foo2329.Foo foo -> Some foo
        | Foo2329.Bar -> None
