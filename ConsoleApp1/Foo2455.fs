namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2455 =
    | Foo of Foo2454
    | Bar

[<RequireQualifiedAccess>]
module Foo2455 =
    let foo: Foo2455 = Foo2455.Foo Foo2454.foo

    let tryGetFoo (foo: Foo2455) : Foo2454 option =
        match foo with
        | Foo2455.Foo foo -> Some foo
        | Foo2455.Bar -> None
