namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6926 =
    | Foo of Foo6925
    | Bar

[<RequireQualifiedAccess>]
module Foo6926 =
    let foo: Foo6926 = Foo6926.Foo Foo6925.foo

    let tryGetFoo (foo: Foo6926) : Foo6925 option =
        match foo with
        | Foo6926.Foo foo -> Some foo
        | Foo6926.Bar -> None
