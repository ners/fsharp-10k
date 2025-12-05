namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6794 =
    | Foo of Foo6793
    | Bar

[<RequireQualifiedAccess>]
module Foo6794 =
    let foo: Foo6794 = Foo6794.Foo Foo6793.foo

    let tryGetFoo (foo: Foo6794) : Foo6793 option =
        match foo with
        | Foo6794.Foo foo -> Some foo
        | Foo6794.Bar -> None
