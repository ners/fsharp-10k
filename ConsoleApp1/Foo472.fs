namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo472 =
    | Foo of Foo471
    | Bar

[<RequireQualifiedAccess>]
module Foo472 =
    let foo: Foo472 = Foo472.Foo Foo471.foo

    let tryGetFoo (foo: Foo472) : Foo471 option =
        match foo with
        | Foo472.Foo foo -> Some foo
        | Foo472.Bar -> None
