namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2443 =
    | Foo of Foo2442
    | Bar

[<RequireQualifiedAccess>]
module Foo2443 =
    let foo: Foo2443 = Foo2443.Foo Foo2442.foo

    let tryGetFoo (foo: Foo2443) : Foo2442 option =
        match foo with
        | Foo2443.Foo foo -> Some foo
        | Foo2443.Bar -> None
