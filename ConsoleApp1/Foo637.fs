namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo637 =
    | Foo of Foo636
    | Bar

[<RequireQualifiedAccess>]
module Foo637 =
    let foo: Foo637 = Foo637.Foo Foo636.foo

    let tryGetFoo (foo: Foo637) : Foo636 option =
        match foo with
        | Foo637.Foo foo -> Some foo
        | Foo637.Bar -> None
