namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9771 =
    | Foo of Foo9770
    | Bar

[<RequireQualifiedAccess>]
module Foo9771 =
    let foo: Foo9771 = Foo9771.Foo Foo9770.foo

    let tryGetFoo (foo: Foo9771) : Foo9770 option =
        match foo with
        | Foo9771.Foo foo -> Some foo
        | Foo9771.Bar -> None
