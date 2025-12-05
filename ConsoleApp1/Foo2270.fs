namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2270 =
    | Foo of Foo2269
    | Bar

[<RequireQualifiedAccess>]
module Foo2270 =
    let foo: Foo2270 = Foo2270.Foo Foo2269.foo

    let tryGetFoo (foo: Foo2270) : Foo2269 option =
        match foo with
        | Foo2270.Foo foo -> Some foo
        | Foo2270.Bar -> None
