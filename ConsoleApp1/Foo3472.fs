namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3472 =
    | Foo of Foo3471
    | Bar

[<RequireQualifiedAccess>]
module Foo3472 =
    let foo: Foo3472 = Foo3472.Foo Foo3471.foo

    let tryGetFoo (foo: Foo3472) : Foo3471 option =
        match foo with
        | Foo3472.Foo foo -> Some foo
        | Foo3472.Bar -> None
