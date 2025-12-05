namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2249 =
    | Foo of Foo2248
    | Bar

[<RequireQualifiedAccess>]
module Foo2249 =
    let foo: Foo2249 = Foo2249.Foo Foo2248.foo

    let tryGetFoo (foo: Foo2249) : Foo2248 option =
        match foo with
        | Foo2249.Foo foo -> Some foo
        | Foo2249.Bar -> None
