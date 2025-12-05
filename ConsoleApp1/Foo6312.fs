namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6312 =
    | Foo of Foo6311
    | Bar

[<RequireQualifiedAccess>]
module Foo6312 =
    let foo: Foo6312 = Foo6312.Foo Foo6311.foo

    let tryGetFoo (foo: Foo6312) : Foo6311 option =
        match foo with
        | Foo6312.Foo foo -> Some foo
        | Foo6312.Bar -> None
