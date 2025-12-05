namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo465 =
    | Foo of Foo464
    | Bar

[<RequireQualifiedAccess>]
module Foo465 =
    let foo: Foo465 = Foo465.Foo Foo464.foo

    let tryGetFoo (foo: Foo465) : Foo464 option =
        match foo with
        | Foo465.Foo foo -> Some foo
        | Foo465.Bar -> None
