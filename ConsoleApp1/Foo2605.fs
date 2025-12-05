namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2605 =
    | Foo of Foo2604
    | Bar

[<RequireQualifiedAccess>]
module Foo2605 =
    let foo: Foo2605 = Foo2605.Foo Foo2604.foo

    let tryGetFoo (foo: Foo2605) : Foo2604 option =
        match foo with
        | Foo2605.Foo foo -> Some foo
        | Foo2605.Bar -> None
