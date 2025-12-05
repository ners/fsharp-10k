namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2369 =
    | Foo of Foo2368
    | Bar

[<RequireQualifiedAccess>]
module Foo2369 =
    let foo: Foo2369 = Foo2369.Foo Foo2368.foo

    let tryGetFoo (foo: Foo2369) : Foo2368 option =
        match foo with
        | Foo2369.Foo foo -> Some foo
        | Foo2369.Bar -> None
