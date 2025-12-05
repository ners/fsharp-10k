namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2562 =
    | Foo of Foo2561
    | Bar

[<RequireQualifiedAccess>]
module Foo2562 =
    let foo: Foo2562 = Foo2562.Foo Foo2561.foo

    let tryGetFoo (foo: Foo2562) : Foo2561 option =
        match foo with
        | Foo2562.Foo foo -> Some foo
        | Foo2562.Bar -> None
