namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo517 =
    | Foo of Foo516
    | Bar

[<RequireQualifiedAccess>]
module Foo517 =
    let foo: Foo517 = Foo517.Foo Foo516.foo

    let tryGetFoo (foo: Foo517) : Foo516 option =
        match foo with
        | Foo517.Foo foo -> Some foo
        | Foo517.Bar -> None
