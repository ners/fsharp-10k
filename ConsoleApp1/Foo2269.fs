namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2269 =
    | Foo of Foo2268
    | Bar

[<RequireQualifiedAccess>]
module Foo2269 =
    let foo: Foo2269 = Foo2269.Foo Foo2268.foo

    let tryGetFoo (foo: Foo2269) : Foo2268 option =
        match foo with
        | Foo2269.Foo foo -> Some foo
        | Foo2269.Bar -> None
