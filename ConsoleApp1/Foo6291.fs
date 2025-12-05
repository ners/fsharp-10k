namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6291 =
    | Foo of Foo6290
    | Bar

[<RequireQualifiedAccess>]
module Foo6291 =
    let foo: Foo6291 = Foo6291.Foo Foo6290.foo

    let tryGetFoo (foo: Foo6291) : Foo6290 option =
        match foo with
        | Foo6291.Foo foo -> Some foo
        | Foo6291.Bar -> None
