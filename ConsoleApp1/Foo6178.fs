namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6178 =
    | Foo of Foo6177
    | Bar

[<RequireQualifiedAccess>]
module Foo6178 =
    let foo: Foo6178 = Foo6178.Foo Foo6177.foo

    let tryGetFoo (foo: Foo6178) : Foo6177 option =
        match foo with
        | Foo6178.Foo foo -> Some foo
        | Foo6178.Bar -> None
