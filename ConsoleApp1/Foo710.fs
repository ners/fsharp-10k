namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo710 =
    | Foo of Foo709
    | Bar

[<RequireQualifiedAccess>]
module Foo710 =
    let foo: Foo710 = Foo710.Foo Foo709.foo

    let tryGetFoo (foo: Foo710) : Foo709 option =
        match foo with
        | Foo710.Foo foo -> Some foo
        | Foo710.Bar -> None
