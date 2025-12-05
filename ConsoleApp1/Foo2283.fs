namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2283 =
    | Foo of Foo2282
    | Bar

[<RequireQualifiedAccess>]
module Foo2283 =
    let foo: Foo2283 = Foo2283.Foo Foo2282.foo

    let tryGetFoo (foo: Foo2283) : Foo2282 option =
        match foo with
        | Foo2283.Foo foo -> Some foo
        | Foo2283.Bar -> None
