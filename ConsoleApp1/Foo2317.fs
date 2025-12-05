namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2317 =
    | Foo of Foo2316
    | Bar

[<RequireQualifiedAccess>]
module Foo2317 =
    let foo: Foo2317 = Foo2317.Foo Foo2316.foo

    let tryGetFoo (foo: Foo2317) : Foo2316 option =
        match foo with
        | Foo2317.Foo foo -> Some foo
        | Foo2317.Bar -> None
