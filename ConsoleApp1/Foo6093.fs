namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6093 =
    | Foo of Foo6092
    | Bar

[<RequireQualifiedAccess>]
module Foo6093 =
    let foo: Foo6093 = Foo6093.Foo Foo6092.foo

    let tryGetFoo (foo: Foo6093) : Foo6092 option =
        match foo with
        | Foo6093.Foo foo -> Some foo
        | Foo6093.Bar -> None
