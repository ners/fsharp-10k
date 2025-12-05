namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2512 =
    | Foo of Foo2511
    | Bar

[<RequireQualifiedAccess>]
module Foo2512 =
    let foo: Foo2512 = Foo2512.Foo Foo2511.foo

    let tryGetFoo (foo: Foo2512) : Foo2511 option =
        match foo with
        | Foo2512.Foo foo -> Some foo
        | Foo2512.Bar -> None
