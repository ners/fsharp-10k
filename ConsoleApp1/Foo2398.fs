namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2398 =
    | Foo of Foo2397
    | Bar

[<RequireQualifiedAccess>]
module Foo2398 =
    let foo: Foo2398 = Foo2398.Foo Foo2397.foo

    let tryGetFoo (foo: Foo2398) : Foo2397 option =
        match foo with
        | Foo2398.Foo foo -> Some foo
        | Foo2398.Bar -> None
