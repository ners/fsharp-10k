namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6313 =
    | Foo of Foo6312
    | Bar

[<RequireQualifiedAccess>]
module Foo6313 =
    let foo: Foo6313 = Foo6313.Foo Foo6312.foo

    let tryGetFoo (foo: Foo6313) : Foo6312 option =
        match foo with
        | Foo6313.Foo foo -> Some foo
        | Foo6313.Bar -> None
