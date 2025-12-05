namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8931 =
    | Foo of Foo8930
    | Bar

[<RequireQualifiedAccess>]
module Foo8931 =
    let foo: Foo8931 = Foo8931.Foo Foo8930.foo

    let tryGetFoo (foo: Foo8931) : Foo8930 option =
        match foo with
        | Foo8931.Foo foo -> Some foo
        | Foo8931.Bar -> None
