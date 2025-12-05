namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9770 =
    | Foo of Foo9769
    | Bar

[<RequireQualifiedAccess>]
module Foo9770 =
    let foo: Foo9770 = Foo9770.Foo Foo9769.foo

    let tryGetFoo (foo: Foo9770) : Foo9769 option =
        match foo with
        | Foo9770.Foo foo -> Some foo
        | Foo9770.Bar -> None
