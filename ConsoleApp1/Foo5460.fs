namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5460 =
    | Foo of Foo5459
    | Bar

[<RequireQualifiedAccess>]
module Foo5460 =
    let foo: Foo5460 = Foo5460.Foo Foo5459.foo

    let tryGetFoo (foo: Foo5460) : Foo5459 option =
        match foo with
        | Foo5460.Foo foo -> Some foo
        | Foo5460.Bar -> None
