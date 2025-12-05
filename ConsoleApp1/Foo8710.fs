namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8710 =
    | Foo of Foo8709
    | Bar

[<RequireQualifiedAccess>]
module Foo8710 =
    let foo: Foo8710 = Foo8710.Foo Foo8709.foo

    let tryGetFoo (foo: Foo8710) : Foo8709 option =
        match foo with
        | Foo8710.Foo foo -> Some foo
        | Foo8710.Bar -> None
