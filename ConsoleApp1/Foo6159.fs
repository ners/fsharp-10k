namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6159 =
    | Foo of Foo6158
    | Bar

[<RequireQualifiedAccess>]
module Foo6159 =
    let foo: Foo6159 = Foo6159.Foo Foo6158.foo

    let tryGetFoo (foo: Foo6159) : Foo6158 option =
        match foo with
        | Foo6159.Foo foo -> Some foo
        | Foo6159.Bar -> None
