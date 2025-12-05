namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo636 =
    | Foo of Foo635
    | Bar

[<RequireQualifiedAccess>]
module Foo636 =
    let foo: Foo636 = Foo636.Foo Foo635.foo

    let tryGetFoo (foo: Foo636) : Foo635 option =
        match foo with
        | Foo636.Foo foo -> Some foo
        | Foo636.Bar -> None
