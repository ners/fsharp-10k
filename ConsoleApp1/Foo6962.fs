namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6962 =
    | Foo of Foo6961
    | Bar

[<RequireQualifiedAccess>]
module Foo6962 =
    let foo: Foo6962 = Foo6962.Foo Foo6961.foo

    let tryGetFoo (foo: Foo6962) : Foo6961 option =
        match foo with
        | Foo6962.Foo foo -> Some foo
        | Foo6962.Bar -> None
