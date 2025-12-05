namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo409 =
    | Foo of Foo408
    | Bar

[<RequireQualifiedAccess>]
module Foo409 =
    let foo: Foo409 = Foo409.Foo Foo408.foo

    let tryGetFoo (foo: Foo409) : Foo408 option =
        match foo with
        | Foo409.Foo foo -> Some foo
        | Foo409.Bar -> None
