namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2351 =
    | Foo of Foo2350
    | Bar

[<RequireQualifiedAccess>]
module Foo2351 =
    let foo: Foo2351 = Foo2351.Foo Foo2350.foo

    let tryGetFoo (foo: Foo2351) : Foo2350 option =
        match foo with
        | Foo2351.Foo foo -> Some foo
        | Foo2351.Bar -> None
