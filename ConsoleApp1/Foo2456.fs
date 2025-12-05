namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2456 =
    | Foo of Foo2455
    | Bar

[<RequireQualifiedAccess>]
module Foo2456 =
    let foo: Foo2456 = Foo2456.Foo Foo2455.foo

    let tryGetFoo (foo: Foo2456) : Foo2455 option =
        match foo with
        | Foo2456.Foo foo -> Some foo
        | Foo2456.Bar -> None
