namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2266 =
    | Foo of Foo2265
    | Bar

[<RequireQualifiedAccess>]
module Foo2266 =
    let foo: Foo2266 = Foo2266.Foo Foo2265.foo

    let tryGetFoo (foo: Foo2266) : Foo2265 option =
        match foo with
        | Foo2266.Foo foo -> Some foo
        | Foo2266.Bar -> None
