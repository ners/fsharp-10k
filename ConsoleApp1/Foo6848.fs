namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6848 =
    | Foo of Foo6847
    | Bar

[<RequireQualifiedAccess>]
module Foo6848 =
    let foo: Foo6848 = Foo6848.Foo Foo6847.foo

    let tryGetFoo (foo: Foo6848) : Foo6847 option =
        match foo with
        | Foo6848.Foo foo -> Some foo
        | Foo6848.Bar -> None
