namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6195 =
    | Foo of Foo6194
    | Bar

[<RequireQualifiedAccess>]
module Foo6195 =
    let foo: Foo6195 = Foo6195.Foo Foo6194.foo

    let tryGetFoo (foo: Foo6195) : Foo6194 option =
        match foo with
        | Foo6195.Foo foo -> Some foo
        | Foo6195.Bar -> None
