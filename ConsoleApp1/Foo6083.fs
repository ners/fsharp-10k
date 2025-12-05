namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6083 =
    | Foo of Foo6082
    | Bar

[<RequireQualifiedAccess>]
module Foo6083 =
    let foo: Foo6083 = Foo6083.Foo Foo6082.foo

    let tryGetFoo (foo: Foo6083) : Foo6082 option =
        match foo with
        | Foo6083.Foo foo -> Some foo
        | Foo6083.Bar -> None
