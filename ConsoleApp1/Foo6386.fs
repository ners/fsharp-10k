namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6386 =
    | Foo of Foo6385
    | Bar

[<RequireQualifiedAccess>]
module Foo6386 =
    let foo: Foo6386 = Foo6386.Foo Foo6385.foo

    let tryGetFoo (foo: Foo6386) : Foo6385 option =
        match foo with
        | Foo6386.Foo foo -> Some foo
        | Foo6386.Bar -> None
