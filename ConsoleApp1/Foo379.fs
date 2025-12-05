namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo379 =
    | Foo of Foo378
    | Bar

[<RequireQualifiedAccess>]
module Foo379 =
    let foo: Foo379 = Foo379.Foo Foo378.foo

    let tryGetFoo (foo: Foo379) : Foo378 option =
        match foo with
        | Foo379.Foo foo -> Some foo
        | Foo379.Bar -> None
