namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo356 =
    | Foo of Foo355
    | Bar

[<RequireQualifiedAccess>]
module Foo356 =
    let foo: Foo356 = Foo356.Foo Foo355.foo

    let tryGetFoo (foo: Foo356) : Foo355 option =
        match foo with
        | Foo356.Foo foo -> Some foo
        | Foo356.Bar -> None
