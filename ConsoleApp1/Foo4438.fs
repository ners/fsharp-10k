namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4438 =
    | Foo of Foo4437
    | Bar

[<RequireQualifiedAccess>]
module Foo4438 =
    let foo: Foo4438 = Foo4438.Foo Foo4437.foo

    let tryGetFoo (foo: Foo4438) : Foo4437 option =
        match foo with
        | Foo4438.Foo foo -> Some foo
        | Foo4438.Bar -> None
