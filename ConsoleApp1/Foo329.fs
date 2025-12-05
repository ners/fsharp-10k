namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo329 =
    | Foo of Foo328
    | Bar

[<RequireQualifiedAccess>]
module Foo329 =
    let foo: Foo329 = Foo329.Foo Foo328.foo

    let tryGetFoo (foo: Foo329) : Foo328 option =
        match foo with
        | Foo329.Foo foo -> Some foo
        | Foo329.Bar -> None
