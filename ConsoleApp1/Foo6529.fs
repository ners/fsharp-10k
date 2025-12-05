namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6529 =
    | Foo of Foo6528
    | Bar

[<RequireQualifiedAccess>]
module Foo6529 =
    let foo: Foo6529 = Foo6529.Foo Foo6528.foo

    let tryGetFoo (foo: Foo6529) : Foo6528 option =
        match foo with
        | Foo6529.Foo foo -> Some foo
        | Foo6529.Bar -> None
