namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo724 =
    | Foo of Foo723
    | Bar

[<RequireQualifiedAccess>]
module Foo724 =
    let foo: Foo724 = Foo724.Foo Foo723.foo

    let tryGetFoo (foo: Foo724) : Foo723 option =
        match foo with
        | Foo724.Foo foo -> Some foo
        | Foo724.Bar -> None
