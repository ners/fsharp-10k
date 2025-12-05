namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6885 =
    | Foo of Foo6884
    | Bar

[<RequireQualifiedAccess>]
module Foo6885 =
    let foo: Foo6885 = Foo6885.Foo Foo6884.foo

    let tryGetFoo (foo: Foo6885) : Foo6884 option =
        match foo with
        | Foo6885.Foo foo -> Some foo
        | Foo6885.Bar -> None
