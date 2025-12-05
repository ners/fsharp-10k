namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6960 =
    | Foo of Foo6959
    | Bar

[<RequireQualifiedAccess>]
module Foo6960 =
    let foo: Foo6960 = Foo6960.Foo Foo6959.foo

    let tryGetFoo (foo: Foo6960) : Foo6959 option =
        match foo with
        | Foo6960.Foo foo -> Some foo
        | Foo6960.Bar -> None
