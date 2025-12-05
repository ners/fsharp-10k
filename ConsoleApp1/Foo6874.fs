namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6874 =
    | Foo of Foo6873
    | Bar

[<RequireQualifiedAccess>]
module Foo6874 =
    let foo: Foo6874 = Foo6874.Foo Foo6873.foo

    let tryGetFoo (foo: Foo6874) : Foo6873 option =
        match foo with
        | Foo6874.Foo foo -> Some foo
        | Foo6874.Bar -> None
