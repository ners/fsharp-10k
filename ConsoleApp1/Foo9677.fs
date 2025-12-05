namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9677 =
    | Foo of Foo9676
    | Bar

[<RequireQualifiedAccess>]
module Foo9677 =
    let foo: Foo9677 = Foo9677.Foo Foo9676.foo

    let tryGetFoo (foo: Foo9677) : Foo9676 option =
        match foo with
        | Foo9677.Foo foo -> Some foo
        | Foo9677.Bar -> None
