namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6484 =
    | Foo of Foo6483
    | Bar

[<RequireQualifiedAccess>]
module Foo6484 =
    let foo: Foo6484 = Foo6484.Foo Foo6483.foo

    let tryGetFoo (foo: Foo6484) : Foo6483 option =
        match foo with
        | Foo6484.Foo foo -> Some foo
        | Foo6484.Bar -> None
