namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6110 =
    | Foo of Foo6109
    | Bar

[<RequireQualifiedAccess>]
module Foo6110 =
    let foo: Foo6110 = Foo6110.Foo Foo6109.foo

    let tryGetFoo (foo: Foo6110) : Foo6109 option =
        match foo with
        | Foo6110.Foo foo -> Some foo
        | Foo6110.Bar -> None
