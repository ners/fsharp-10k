namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2282 =
    | Foo of Foo2281
    | Bar

[<RequireQualifiedAccess>]
module Foo2282 =
    let foo: Foo2282 = Foo2282.Foo Foo2281.foo

    let tryGetFoo (foo: Foo2282) : Foo2281 option =
        match foo with
        | Foo2282.Foo foo -> Some foo
        | Foo2282.Bar -> None
