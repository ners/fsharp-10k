namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2477 =
    | Foo of Foo2476
    | Bar

[<RequireQualifiedAccess>]
module Foo2477 =
    let foo: Foo2477 = Foo2477.Foo Foo2476.foo

    let tryGetFoo (foo: Foo2477) : Foo2476 option =
        match foo with
        | Foo2477.Foo foo -> Some foo
        | Foo2477.Bar -> None
