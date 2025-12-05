namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo725 =
    | Foo of Foo724
    | Bar

[<RequireQualifiedAccess>]
module Foo725 =
    let foo: Foo725 = Foo725.Foo Foo724.foo

    let tryGetFoo (foo: Foo725) : Foo724 option =
        match foo with
        | Foo725.Foo foo -> Some foo
        | Foo725.Bar -> None
