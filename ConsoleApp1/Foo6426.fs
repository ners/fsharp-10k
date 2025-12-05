namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6426 =
    | Foo of Foo6425
    | Bar

[<RequireQualifiedAccess>]
module Foo6426 =
    let foo: Foo6426 = Foo6426.Foo Foo6425.foo

    let tryGetFoo (foo: Foo6426) : Foo6425 option =
        match foo with
        | Foo6426.Foo foo -> Some foo
        | Foo6426.Bar -> None
