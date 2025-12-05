namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo885 =
    | Foo of Foo884
    | Bar

[<RequireQualifiedAccess>]
module Foo885 =
    let foo: Foo885 = Foo885.Foo Foo884.foo

    let tryGetFoo (foo: Foo885) : Foo884 option =
        match foo with
        | Foo885.Foo foo -> Some foo
        | Foo885.Bar -> None
