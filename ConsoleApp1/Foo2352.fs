namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2352 =
    | Foo of Foo2351
    | Bar

[<RequireQualifiedAccess>]
module Foo2352 =
    let foo: Foo2352 = Foo2352.Foo Foo2351.foo

    let tryGetFoo (foo: Foo2352) : Foo2351 option =
        match foo with
        | Foo2352.Foo foo -> Some foo
        | Foo2352.Bar -> None
