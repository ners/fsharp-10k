namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo584 =
    | Foo of Foo583
    | Bar

[<RequireQualifiedAccess>]
module Foo584 =
    let foo: Foo584 = Foo584.Foo Foo583.foo

    let tryGetFoo (foo: Foo584) : Foo583 option =
        match foo with
        | Foo584.Foo foo -> Some foo
        | Foo584.Bar -> None
