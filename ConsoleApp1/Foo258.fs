namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo258 =
    | Foo of Foo257
    | Bar

[<RequireQualifiedAccess>]
module Foo258 =
    let foo: Foo258 = Foo258.Foo Foo257.foo

    let tryGetFoo (foo: Foo258) : Foo257 option =
        match foo with
        | Foo258.Foo foo -> Some foo
        | Foo258.Bar -> None
