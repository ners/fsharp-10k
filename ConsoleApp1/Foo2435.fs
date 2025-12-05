namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2435 =
    | Foo of Foo2434
    | Bar

[<RequireQualifiedAccess>]
module Foo2435 =
    let foo: Foo2435 = Foo2435.Foo Foo2434.foo

    let tryGetFoo (foo: Foo2435) : Foo2434 option =
        match foo with
        | Foo2435.Foo foo -> Some foo
        | Foo2435.Bar -> None
