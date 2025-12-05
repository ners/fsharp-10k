namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2368 =
    | Foo of Foo2367
    | Bar

[<RequireQualifiedAccess>]
module Foo2368 =
    let foo: Foo2368 = Foo2368.Foo Foo2367.foo

    let tryGetFoo (foo: Foo2368) : Foo2367 option =
        match foo with
        | Foo2368.Foo foo -> Some foo
        | Foo2368.Bar -> None
