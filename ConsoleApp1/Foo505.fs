namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo505 =
    | Foo of Foo504
    | Bar

[<RequireQualifiedAccess>]
module Foo505 =
    let foo: Foo505 = Foo505.Foo Foo504.foo

    let tryGetFoo (foo: Foo505) : Foo504 option =
        match foo with
        | Foo505.Foo foo -> Some foo
        | Foo505.Bar -> None
