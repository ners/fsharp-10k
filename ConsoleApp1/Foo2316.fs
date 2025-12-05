namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2316 =
    | Foo of Foo2315
    | Bar

[<RequireQualifiedAccess>]
module Foo2316 =
    let foo: Foo2316 = Foo2316.Foo Foo2315.foo

    let tryGetFoo (foo: Foo2316) : Foo2315 option =
        match foo with
        | Foo2316.Foo foo -> Some foo
        | Foo2316.Bar -> None
