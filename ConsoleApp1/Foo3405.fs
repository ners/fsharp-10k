namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3405 =
    | Foo of Foo3404
    | Bar

[<RequireQualifiedAccess>]
module Foo3405 =
    let foo: Foo3405 = Foo3405.Foo Foo3404.foo

    let tryGetFoo (foo: Foo3405) : Foo3404 option =
        match foo with
        | Foo3405.Foo foo -> Some foo
        | Foo3405.Bar -> None
