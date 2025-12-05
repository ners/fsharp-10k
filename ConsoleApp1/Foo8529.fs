namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8529 =
    | Foo of Foo8528
    | Bar

[<RequireQualifiedAccess>]
module Foo8529 =
    let foo: Foo8529 = Foo8529.Foo Foo8528.foo

    let tryGetFoo (foo: Foo8529) : Foo8528 option =
        match foo with
        | Foo8529.Foo foo -> Some foo
        | Foo8529.Bar -> None
