namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2319 =
    | Foo of Foo2318
    | Bar

[<RequireQualifiedAccess>]
module Foo2319 =
    let foo: Foo2319 = Foo2319.Foo Foo2318.foo

    let tryGetFoo (foo: Foo2319) : Foo2318 option =
        match foo with
        | Foo2319.Foo foo -> Some foo
        | Foo2319.Bar -> None
