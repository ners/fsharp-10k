namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6560 =
    | Foo of Foo6559
    | Bar

[<RequireQualifiedAccess>]
module Foo6560 =
    let foo: Foo6560 = Foo6560.Foo Foo6559.foo

    let tryGetFoo (foo: Foo6560) : Foo6559 option =
        match foo with
        | Foo6560.Foo foo -> Some foo
        | Foo6560.Bar -> None
