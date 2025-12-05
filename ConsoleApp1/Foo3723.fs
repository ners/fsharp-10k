namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3723 =
    | Foo of Foo3722
    | Bar

[<RequireQualifiedAccess>]
module Foo3723 =
    let foo: Foo3723 = Foo3723.Foo Foo3722.foo

    let tryGetFoo (foo: Foo3723) : Foo3722 option =
        match foo with
        | Foo3723.Foo foo -> Some foo
        | Foo3723.Bar -> None
