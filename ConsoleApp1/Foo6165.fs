namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6165 =
    | Foo of Foo6164
    | Bar

[<RequireQualifiedAccess>]
module Foo6165 =
    let foo: Foo6165 = Foo6165.Foo Foo6164.foo

    let tryGetFoo (foo: Foo6165) : Foo6164 option =
        match foo with
        | Foo6165.Foo foo -> Some foo
        | Foo6165.Bar -> None
